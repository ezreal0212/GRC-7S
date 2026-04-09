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
/// PVCard.xaml 的互動邏輯
/// </summary>
public partial class PVCard : UserControl
{
    public PVCard()
    {
        InitializeComponent();
    }

    // ===== Title =====
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(PVCard), new PropertyMetadata(string.Empty));

    // ===== Value =====
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(double), typeof(PVCard), new PropertyMetadata(0.0, OnValueChanged));

    // ===== Unit =====
    public string Unit
    {
        get => (string)GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    public static readonly DependencyProperty UnitProperty =
        DependencyProperty.Register(nameof(Unit), typeof(string), typeof(PVCard), new PropertyMetadata(""));

    // ===== ValueForeground =====
    public Brush ValueForeground
    {
        get => (Brush)GetValue(ValueForegroundProperty);
        set => SetValue(ValueForegroundProperty, value);
    }

    public static readonly DependencyProperty ValueForegroundProperty =
        DependencyProperty.Register(nameof(ValueForeground), typeof(Brush), typeof(PVCard), new PropertyMetadata(Brushes.DodgerBlue));

    // ===== 自動顏色邏輯 =====
    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (PVCard)d;
        var value = (double)e.NewValue;

        // 👉 你可以依設備邏輯調整
        if (value > 80)
            control.ValueForeground = Brushes.Red;       // Alarm
        else if (value > 50)
            control.ValueForeground = Brushes.Orange;    // Warning
        else
            control.ValueForeground = Brushes.DodgerBlue; // Normal
    }
}

