using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using GPMVVM.Helpers;
using GPMVVM.Models;
using GRC7S.Models;
using GRC7S.ViewModels;

namespace GRC7S.Views.Converter;

public class ShortsTakeCount : IMultiValueConverter
{
    public object? Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2)
            return new List<double>();  // 不能回傳 null

        if (!int.TryParse(values[0]?.ToString(), out int count) || count <= 0)
            return new List<double>();

        var result = new List<double>();

        foreach (var v in values.Skip(1).Take(count))
        {
            if (v == null) continue;

            if (double.TryParse(v.ToString(), out double d))
                result.Add(d);
        }

        return result;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class AddOneConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int i)
            return i + 1;  // 序號從 1 開始
        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BoolToBrushConverter : IValueConverter
{
    public Brush TrueBrush { get; set; } = Brushes.LimeGreen;
    public Brush FalseBrush { get; set; } = Brushes.Gray;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool b)
            return b ? TrueBrush : FalseBrush;

        return FalseBrush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

public class IntToBrushConverter : IValueConverter
{
    public Brush OnBrush { get; set; } = Brushes.LimeGreen;
    public Brush OffBrush { get; set; } = Brushes.Gray;

    public int OnValue { get; set; } = 1;   // Auto Start
    public int OffValue { get; set; } = 2;  // Auto Stop

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
            return OffBrush;

        try
        {
            int v = System.Convert.ToInt32(value);
            return v == OnValue ? OnBrush : OffBrush;
        }
        catch
        {
            return OffBrush;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class IntMultiValueToBrushConverter : IValueConverter
{
    public Brush OnBrush { get; set; } = Brushes.LimeGreen;
    public Brush OffBrush { get; set; } = Brushes.Gray;

    // 例如 "4,5,6"
    public string OnValues { get; set; } = "";

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
            return OffBrush;

        if (!int.TryParse(value.ToString(), out int v))
            return OffBrush;

        var list = OnValues
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => int.Parse(x.Trim()));

        return list.Contains(v) ? OnBrush : OffBrush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class PagePermissionConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2)
            return false;

        // 使用者等級
        if (values[0] is not UserLevel userLevel)
            return false;

        // 全域設定
        if (values[1] is not GlobalSettings settings)
            return false;

        // 頁面名稱
        if (parameter is not PageId page)
            return false;

        return settings.CanAccessPage(userLevel, page);
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class EquipmentStatusConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not short status)
            return "";

        return status switch
        {
            1 => "",
            2 => "IDLE",
            3 => "",
            4 => "HEATING",
            5 => "STABLE",
            6 => "COOLING",
            _ => $"Unknown"
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class EquipmentStatusColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not short s)
            return Brushes.Gray;

        return s switch
        {
            4 => Brushes.Yellow, // Heating
            5 => Brushes.Green,  // Stable (Temperature Holding)
            6 => Brushes.Blue,   // Cooling
            _ => Brushes.Gray
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class OnOffTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value?.ToString() == "1" ? "ON" : "OFF";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public class OnOffBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value?.ToString() == "1" ? Brushes.LimeGreen : Brushes.Red;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public class BakingModeTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value?.ToString() == "1" ? "Stationary" : "Continuous";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public class DescriptionConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
            return null;

        var key = value.ToString();

        if (Application.Current.Resources.Contains(key))
            return Application.Current.Resources[key];

        return key; // 找不到就顯示原始點位名稱
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}


