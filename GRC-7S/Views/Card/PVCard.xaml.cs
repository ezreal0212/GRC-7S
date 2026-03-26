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

    // ===== SetValue =====
    public string SetValue
    {
        get => (string)GetValue(SetValueProperty);
        set => SetValue(SetValueProperty, value);
    }

    public static readonly DependencyProperty SetValueProperty =
        DependencyProperty.Register(nameof(SetValue), typeof(string), typeof(PVCard), new PropertyMetadata(string.Empty));

    // ===== Value =====
    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(PVCard), new PropertyMetadata("0"));

    // ===== Unit =====
    public string Unit
    {
        get => (string)GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    public static readonly DependencyProperty UnitProperty =
        DependencyProperty.Register(nameof(Unit), typeof(string), typeof(PVCard), new PropertyMetadata("Sec"));

    // ===== ValueForeground =====
    public Brush ValueForeground
    {
        get => (Brush)GetValue(ValueForegroundProperty);
        set => SetValue(ValueForegroundProperty, value);
    }

    public static readonly DependencyProperty ValueForegroundProperty =
        DependencyProperty.Register(nameof(ValueForeground), typeof(Brush), typeof(PVCard), new PropertyMetadata(Brushes.Black));

    // ===== 字型大小屬性（可選，有預設值）=====

    /// <summary>標題字型大小（預設 20）</summary>
    public double TitleFontSize
    {
        get => (double)GetValue(TitleFontSizeProperty);
        set => SetValue(TitleFontSizeProperty, value);
    }

    public static readonly DependencyProperty TitleFontSizeProperty =
        DependencyProperty.Register(nameof(TitleFontSize), typeof(double), typeof(PVCard), new PropertyMetadata(20.0));

    /// <summary>設定值字型大小（預設 14）</summary>
    public double SetValueFontSize
    {
        get => (double)GetValue(SetValueFontSizeProperty);
        set => SetValue(SetValueFontSizeProperty, value);
    }

    public static readonly DependencyProperty SetValueFontSizeProperty =
        DependencyProperty.Register(nameof(SetValueFontSize), typeof(double), typeof(PVCard), new PropertyMetadata(14.0));

    /// <summary>實際值字型大小（預設 36）</summary>
    public double ValueFontSize
    {
        get => (double)GetValue(ValueFontSizeProperty);
        set => SetValue(ValueFontSizeProperty, value);
    }

    public static readonly DependencyProperty ValueFontSizeProperty =
        DependencyProperty.Register(nameof(ValueFontSize), typeof(double), typeof(PVCard), new PropertyMetadata(36.0));

    /// <summary>單位字型大小（預設 16）</summary>
    public double UnitFontSize
    {
        get => (double)GetValue(UnitFontSizeProperty);
        set => SetValue(UnitFontSizeProperty, value);
    }

    public static readonly DependencyProperty UnitFontSizeProperty =
        DependencyProperty.Register(nameof(UnitFontSize), typeof(double), typeof(PVCard), new PropertyMetadata(16.0));
}

