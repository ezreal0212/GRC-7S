using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GRC7S.Views;
/// <summary>
/// LogView.xaml 的互動邏輯
/// </summary>
public partial class LogView : UserControl
{
    public LogView()
    {
        InitializeComponent();
    }

    private void dg1_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
    {

    }

    private void MenuItem_SubmenuClosed(object sender, RoutedEventArgs e)
    {

    }
}
