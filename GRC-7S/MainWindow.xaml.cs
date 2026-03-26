using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GRC7S;
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();  // 先讓視窗完整載入

        this.Loaded += (s, e) => {
            // 等視窗都顯示了，才檢查是否重複
            var current = Process.GetCurrentProcess();
            if (Process.GetProcessesByName(current.ProcessName).Length > 1)
            {
                MessageBox.Show("應用程式已在執行中！", "提示",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                Application.Current.Shutdown();
            }
        };
    }

    private void Window_Loaded(object sender, RoutedEventArgs e) => Panel.SetZIndex(PopGrid, int.MaxValue);

    private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var index = ((ListBox)sender).SelectedIndex;
        Application.Current.Resources.MergedDictionaries.Last().Source = index switch
        {
            2 => new Uri("pack://application:,,,/Views/Languages/EN.xaml"),
            1 => new Uri("pack://application:,,,/Views/Languages/CHS.xaml"),
            _ => new Uri("pack://application:,,,/Views/Languages/TW.xaml")
        };

        //// 刷新列表翻譯
        //if (DataContext is Mediator vm)
        //{
        //    foreach (var item in vm.TotalPLCVM.CoaterVM.StatusPointList)
        //    {
        //        item.RefreshLanguage();
        //    }

        //    foreach (var item in vm.TotalPLCVM.CoaterVM.StatusPointOthersList)
        //    {
        //        item.RefreshLanguage();
        //    }
        //}
    }

    protected override void OnClosed(EventArgs e)
    {
        if (DataContext is IDisposable d)
            d.Dispose();
    }
}