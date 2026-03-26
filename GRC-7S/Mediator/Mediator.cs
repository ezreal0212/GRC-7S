using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using GPMVVM.Helpers;
using GPMVVM.Models;
using GRC7S.Models;
using GRC7S.ViewModels;
using Microsoft.AspNetCore.Hosting.Server;
using MongoDB.Driver;
using Serilog;
using GRC7S.Api;

namespace GRC7S;

public partial class Mediator : ObservableObject, IDisposable
{
    public IGate Gate { get; } = new JsonRPCPLCGate();

    public LocalServer APIServer { get; }

    public ApiClient APIClient { get; set; }
    public LogViewModel           LogVM      { get; }
    public MainViewModel          MainVM     { get; }
    public RecipeControlViewModel RecipeVM          { get; }
    public TotalPLCViewModel      TotalPLCVM { get; }
    public AuthenticatorViewModel AuthenticatorVM   { get; }
    public GlobalDialogModel      DialogVM          { get; } = new();

    public TemperatureChartViewModel TemperatureChartVM { get; }
    public TemperatureHistoryViewModel TemperatureHistoryVM { get; }
    public ProductHistoryViewModel ProductHistoryVM { get; }
    public EAPHistoryViewModel EAPHistoryVM { get; }
    public LotHistoryViewModel LotHistoryVM { get; }


    private readonly IDataBase<ProductInfo> _productInfoDB;
    private readonly IDataBase<EAPRecord> _EAPRecordDB;
    private readonly IDataBase<LotInfo> _lotInfoDB;
    private readonly IDataBase<TemperatureRecord> _temperatureRecordDB;
    public Language Language
    {
        get => Get<Language>();
        set
        {
            Set(value);

            DialogVM.Language     = value;
            LogVM.Language = value;
        }
    }
    public string CurrentTime
    {
        get => Get<string>();
        set => Set(value);
    }


    public Mediator()
    {

        var db = new MongoClient("mongodb://localhost:27017").GetDatabase("GP_GRC7S");      
      

        _productInfoDB       = new MongoBase<ProductInfo>( db.GetCollection<ProductInfo>("ProductInfo"));
        _lotInfoDB           = new MongoBase<LotInfo>(db.GetCollection<LotInfo>("LotInfo"));
        _temperatureRecordDB = new MongoBase<TemperatureRecord>(db.GetCollection<TemperatureRecord>("TemperatureRecord"));
        _EAPRecordDB         = new MongoBase<EAPRecord>(db.GetCollection<EAPRecord>("EAPRecord"));

        TotalPLCVM           = new TotalPLCViewModel(Gate, DialogVM, _temperatureRecordDB);
        MainVM               = new MainViewModel();
        AuthenticatorVM      = new AuthenticatorViewModel();
        LogVM                = new LogViewModel(new MongoBase<LogEvent>(db.GetCollection<LogEvent>("EventLogs")), DialogVM);
        RecipeVM             = new RecipeControlViewModel(new MongoBase<PLCRecipe>(db.GetCollection<PLCRecipe>("PLC_Recipes")),
                                              new MongoBase<PLCRecipe>(db.GetCollection<PLCRecipe>("Old_PLC_Recipes")),
                                              DialogVM);
        TemperatureChartVM   = new TemperatureChartViewModel();
        TemperatureHistoryVM = new TemperatureHistoryViewModel(TemperatureChartVM, _temperatureRecordDB);
        ProductHistoryVM     = new ProductHistoryViewModel(DialogVM ,_productInfoDB, _lotInfoDB, _temperatureRecordDB);
        EAPHistoryVM         = new EAPHistoryViewModel(DialogVM, _EAPRecordDB);
        LotHistoryVM         = new LotHistoryViewModel(DialogVM, _lotInfoDB);

        Language             = Language.CHS;

        APIServer = new LocalServer(_EAPRecordDB);
        APIServer.StartAsync();
       
        APIClient = new ApiClient(AuthenticatorVM.Settings, _EAPRecordDB);

        InitAPI();

        MainVM.CheckClosing += async () => {
        var ok = await DialogVM.Show(
        new Dictionary<Language, string>
        {
            { Language.TW,  "是否確定要關閉程式？" },
            { Language.CHS, "是否确定要关闭程序？" },
            { Language.EN,  "Are you sure you want to exit the application?" }
        },

        SupportCancel: true
        );

            if (ok)
            {
                Application.Current.Shutdown();
           
            }
              
        };

        //MainVM.CheckClosing += async () => {
        //    if (User?.Level > UserLevel.Operator)
        //    {
        //        var user = User.Copy()!;
        //        var result = await DialogVM.CheckCondition(new Dictionary<Language, string>
        //                                                                                 {
        //                                                                                     { Language.TW, "請輸入權限密碼：" },
        //                                                                                     { Language.CHS, "请输入权限密码：" },
        //                                                                                     { Language.EN, "Please enter the permission password:" }
        //                                                                                 },
        //                                                                                 new Dictionary<Language, string>
        //                                                                                 {
        //                                                                                     { Language.TW, "驗證" },
        //                                                                                     { Language.CHS, "验证" },
        //                                                                                     { Language.EN, "Identify" }
        //                                                                                 },
        //                                                                                 true,
        //                                                                                 x => (x.ToString() == user.Password,
        //                                                                                       new Dictionary<Language, string>
        //                                                                                       {
        //                                                                                           { Language.TW, "密碼錯誤！" },
        //                                                                                           { Language.CHS, "密码错误！" },
        //                                                                                           { Language.EN, "Wrong password!" }
        //                                                                                       }));

        //        if (result.result)
        //        {
        //            var sb = new StringBuilder();
        //            sb.Append(user.Name);
        //            sb.Append(", Level:");
        //            sb.Append(user.Level.ToString());
        //            sb.Append(", App ShutDown.");
        //            await LogVM.AddToDBAsync(new LogEvent
        //            {
        //                AddedTime   = DateTime.Now,
        //                Type        = EventType.Operator,
        //                Description = sb.ToString(),
        //                Value       = true
        //            });
        //            Application.Current.Dispose(23555277);
        //        }
        //    }
        //    else
        //    {
        //        DialogVM.Show(new Dictionary<Language, string>
        //                                                    {
        //                                                        { Language.TW, "權限不足，不可關閉程式！" },
        //                                                        { Language.CHS, "权限不足，不可关闭程序！" },
        //                                                        { Language.EN, "Insufficient permissions,\ncan't close the program." },
        //                                                        { Language.KR, "권한이 부족하여 프로그램을 종료할 수 없습니다!" }
        //                                                    });
        //    }
        //};
   
        MainVM.LoadedEvent += dp =>
                                     {
                                         if (dp == null)
                                         {
                                             return;
                                         }
                                         _ = dp.InvokeAsync(() =>
                                                            {
                                                                RecipeVM?.InitialLoadCommand.Execute(null);
                                                            },
                                                            DispatcherPriority.SystemIdle);
                                         TotalPLCVM?.StartPLCGate();
                                     };
        

        InitPLCVM();

        InitCommand();

        InitAuthVM();

        LogVM.LogAdded += log => TotalPLCVM.InsertMessage(log);
        MainVM.PropertyChanged += MainVM_PropertyChanged;
        MainVM.MainIdx = 1;

        var timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += (s, e) => CurrentTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        timer.Start();

        CurrentTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");


    }

    private void MainVM_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(MainViewModel.MainIdx))
            return;

        switch (MainVM.MainIdx)
        {
            case 2: // LOG
                LogVM.TodayCommand.Execute(null);
                break;

            case 3: // PRODUCT HISTORY
                ProductHistoryVM.TodayCommand.Execute(null);
                break;

           
        }
    }

    public void Dispose()
    {
        APIServer.StopAsync();
        TemperatureHistoryVM.Dispose();
        TotalPLCVM?.Dispose();
    }
}