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
/// RecipeControl.xaml 的互動邏輯
/// </summary>
public partial class RecipeControl : UserControl
{
    public RecipeControl()
    {
        InitializeComponent();
    }
    private void UserControl_Loaded(object sender, RoutedEventArgs e)
    {

    }

    private async void TextBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is not TextBox tb)
        {
            return;
        }

        await Task.Delay(15);

        tb.SelectAll();
    }

    private void DataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e) => TC.SelectedIndex = 0;
}
