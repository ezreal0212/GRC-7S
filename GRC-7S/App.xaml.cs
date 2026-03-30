using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using GPMVVM.MongoDB.Helpers;
using GPMVVM.MongoDB.Models;
using Microsoft.Win32;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using Serilog;

namespace GRC7S;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public App()
    {
        Log.Logger = new LoggerConfiguration().MinimumLevel.Debug()
                                              .WriteTo.File(@"C:\GP\Logs\log.txt",
                                                            rollingInterval: RollingInterval.Day,
                                                            shared: true,
                                                            encoding: Encoding.UTF8,
                                                            retainedFileTimeLimit: TimeSpan.FromDays(180))
                                              .CreateLogger();

        AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Error((Exception)e.ExceptionObject, "");

        TaskScheduler.UnobservedTaskException += (_, e) => {
            Log.Error(e.Exception, "");
            e.SetObserved();
        };

        DispatcherUnhandledException += (_, e) => {
            e.Handled = true;
            Log.Error(e.Exception, "");
        };

        //! 當啟MongoDB服務或進程不存在時動MongoDB
        if (Process.GetProcessesByName("mongod").Length == 0)
        {
            var path = GetServiceInstallPath("MongoDB");
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                var cfgpath = @$"{Path.GetDirectoryName(path)}\mongod.cfg";
                var arg     = $"--config \"{cfgpath}\"";
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName    = path,
                        Arguments   = arg,
                        WindowStyle = ProcessWindowStyle.Hidden
                    }
                };
                process.Start();
            }
        }

        BsonSerializer.RegisterSerializer(typeof(DateTime), DateTimeSerializer.LocalInstance);
        MongoBsonConventions.RegisterConventions();
        PolymorphismRegistration.AutoRegisterAllPolymorphicTypes();
    }

    private string? GetServiceInstallPath(string serviceName)
    {
        var imagePath = Registry.LocalMachine.OpenSubKey($@"SYSTEM\CurrentControlSet\services\{serviceName}")?.GetValue("ImagePath") as string;
        if (string.IsNullOrEmpty(imagePath))
        {
            return imagePath;
        }

        if (imagePath[0] == '"')
        {
            return imagePath[1..imagePath.IndexOf('"', 1)];
        }

        var indexOfParameters = imagePath.IndexOf(' ');

        return indexOfParameters >= 0 ? imagePath.Remove(indexOfParameters) : imagePath;
    }

    private void Application_Startup(object sender, StartupEventArgs e)
    {

        var main = new MainWindow();
        main.Show();
    }

    private void Application_SessionEnding(object sender, SessionEndingCancelEventArgs e) => Log.Error("程序未正常中止");

    private void Application_Exit(object sender, ExitEventArgs e)
    {
        try
        {
           
            if (MainWindow?.DataContext is Mediator mediator)
            {
                Log.Information("Application exiting, stopping API server...");

             
                mediator.APIServer.StopAsync().GetAwaiter().GetResult();

                Log.Information("API server stopped successfully");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error stopping API server during application exit");
        }

        if (e.ApplicationExitCode != 23555277)
        {
            Log.Debug("程序未經授權中止");
        }

        // 确保日志刷新
        Log.CloseAndFlush();
    }



}