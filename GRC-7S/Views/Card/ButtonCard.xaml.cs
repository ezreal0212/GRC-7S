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
/// ButtonCard.xaml 的互動邏輯
/// </summary>
public partial class ButtonCard : UserControl
{
    public ButtonCard()
    {
        InitializeComponent();
    }

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(ButtonCard));

    public object Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public static readonly DependencyProperty ContentProperty =
        DependencyProperty.Register(nameof(Content), typeof(object), typeof(ButtonCard));

    public int ClickInterval
    {
        get => (int)GetValue(ClickIntervalProperty);
        set => SetValue(ClickIntervalProperty, value);
    }

    public static readonly DependencyProperty ClickIntervalProperty =
        DependencyProperty.Register(nameof(ClickInterval),
            typeof(int),
            typeof(ButtonCard),
            new PropertyMetadata(1000));


}
