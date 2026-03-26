using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using GRC7S.Models;
using GPMVVM.Helpers;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using OxyPlot.Wpf;

namespace GRC7S.ViewModels;

public class TemperatureChartViewModel : INotifyPropertyChanged
{
    public PlotModel Chart { get; }
    private readonly object _lock = new();

    /// <summary> key = Description </summary>
    public Dictionary<string, LineInfo> Lines { get; } = new();

    private readonly OxyColor bordercolor = OxyColor.FromRgb(174, 187, 168);
    private readonly OxyColor fontcolor   = OxyColor.FromRgb(50, 70, 60);

    public TemperatureChartViewModel()
    {
        Chart = new ViewResolvingPlotModel
        {
            DefaultFont = "Microsoft JhengHei",
            PlotAreaBorderColor = bordercolor,
            PlotAreaBorderThickness = new OxyThickness(0, 1, 1, 0),
            PlotMargins = new OxyThickness(50, 10, 10, 40),
        };

        Chart.Legends.Add(new Legend
        {
            LegendPlacement = LegendPlacement.Outside,
            LegendPosition  = LegendPosition.RightTop,
            LegendBackground = OxyColor.FromAColor(200, OxyColors.White),
            LegendBorder = OxyColors.Black,
        });

        Chart.Axes.Add(new LinearAxis
        {
            Title = "Temperature (°C)",
            Position = AxisPosition.Left,
            TextColor = fontcolor,
            AxislineColor = bordercolor,
            MajorGridlineColor = bordercolor,
            MajorGridlineStyle = LineStyle.Dot
        });

        Chart.Axes.Add(new DateTimeAxis
        {
            Title = "Time",
            Position = AxisPosition.Bottom,
            StringFormat = "HH:mm:ss",
            TextColor = fontcolor,
            AxislineColor = bordercolor,
            MajorGridlineColor = bordercolor,
            MajorGridlineStyle = LineStyle.Dot
        });
    }

    #region 即時更新

    public void UpdateGraph(TemperatureRecord record)
    {
        if (record == null) return;

        lock (_lock)
        {
            foreach (var t in record.TemperatureList)
            {
                if (!double.TryParse(t.Data, out var v))
                    continue;

                var line = GetOrCreateLine(t.Description);
                line.AddPoint(record.TimeStamp, v);
            }

            ApplyRealtimeXAxis();
            AutoScaleYAxis();

            Chart.InvalidatePlot(true);
            NotifyPropertyChanged(nameof(Chart));
        }
    }

    #endregion

    #region 查詢還原（Search）

    public void RestoreGraph(List<TemperatureRecord> list)
    {
        if (list == null || list.Count == 0)
            return;

        lock (_lock)
        {
            ClearGraphInternal();

            //  決定線條結構順序
            var orderedDescriptions = list
                .SelectMany(r => r.TemperatureList)
                .Select(t => t.Description)
                .Distinct()
                .OrderBy(GetGroupOrder)
                .ThenBy(ExtractNumber)
                .ToList();

            //  先建線（影響 Legend / 顏色 / Z-order）
            double colorStep = 1.0 / Math.Max(1, orderedDescriptions.Count);
            for (int i = 0; i < orderedDescriptions.Count; i++)
            {
                var color = OxyColor.FromHsv(i * colorStep, 1, 1);
                var line  = GetOrCreateLine(orderedDescriptions[i]);

                line.Series.Color      = color;
                line.Series.MarkerFill = color;
            }

            //  再灌資料
            foreach (var r in list)
            {
                foreach (var t in r.TemperatureList)
                {
                    if (!double.TryParse(t.Data, out var v))
                        continue;

                    Lines[t.Description].AddPoint(r.TimeStamp, v);
                }
            }

            //  Search 模式 X 軸
            ApplySearchXAxis(list);
            AutoScaleYAxis();

            Chart.InvalidatePlot(true);
            NotifyPropertyChanged(nameof(Chart));
        }
    }

    #endregion

    #region Axis helpers

    private void ApplyRealtimeXAxis()
    {
        var axis = Chart.Axes.OfType<DateTimeAxis>().FirstOrDefault();
        if (axis == null) return;

        var end   = DateTime.Now;
        var start = end.AddHours(-2);

        axis.Minimum = DateTimeAxis.ToDouble(start);
        axis.Maximum = DateTimeAxis.ToDouble(end);
    }

    private void ApplySearchXAxis(List<TemperatureRecord> list)
    {
        var axis = Chart.Axes.OfType<DateTimeAxis>().FirstOrDefault();
        if (axis == null) return;

        var min = list.Min(r => r.TimeStamp);
        var max = list.Max(r => r.TimeStamp);

        axis.Minimum = DateTimeAxis.ToDouble(min);
        axis.Maximum = DateTimeAxis.ToDouble(max);
    }

    private void AutoScaleYAxis()
    {
        var axis = Chart.Axes.OfType<LinearAxis>().FirstOrDefault();
        if (axis == null) return;

        axis.Minimum = double.NaN;
        axis.Maximum = double.NaN;
    }

    #endregion

    #region Line helpers

    private LineInfo GetOrCreateLine(string desc)
    {
        if (!Lines.TryGetValue(desc, out var info))
        {
            var series = new LineSeries
            {
                Title = desc,
                StrokeThickness = 1.5,
                LineStyle = LineStyle.Solid,
                MarkerType = MarkerType.None,
            };

            info = new LineInfo(desc, series);
            Lines.Add(desc, info);
            Chart.Series.Add(series);
        }

        return info;
    }

    public void ClearGraph()
    {
        lock (_lock)
        {
            ClearGraphInternal();
            Chart.InvalidatePlot(true);
        }
    }

    private void ClearGraphInternal()
    {
        foreach (var line in Lines.Values)
            line.Clear();
    }

    public void ForceRealtimeView()
    {
        lock (_lock)
        {
            ApplyRealtimeXAxis();
            AutoScaleYAxis();

            Chart.InvalidatePlot(true);
            NotifyPropertyChanged(nameof(Chart));
        }
    }

    #endregion

    #region 排序規則

    private int ExtractNumber(string s)
    {
        var digits = new string(s.Where(char.IsDigit).ToArray());
        return int.TryParse(digits, out var v) ? v : 0;
    }

    private int GetGroupOrder(string s)
    {
        if (s.StartsWith("Low", StringComparison.OrdinalIgnoreCase))
            return 0;

        if (s.StartsWith("Up", StringComparison.OrdinalIgnoreCase))
            return 1;

        return 99;
    }

    #endregion

    #region Export

    public void ExportToPng(string filePath, int width = 1200, int height = 600)
    {
        if (Chart == null)
            return;

        var originalBackground = Chart.Background;
        var originalTextColor  = Chart.TextColor;

        try
        {
            Chart.Background = OxyColors.White;
            Chart.TextColor  = OxyColors.Black;

            PngExporter.Export(
                Chart,
                filePath,
                width,
                height,
                96
            );
        }
        finally
        {
            Chart.Background = originalBackground;
            Chart.TextColor  = originalTextColor;
        }
    }

    #endregion

    public event PropertyChangedEventHandler PropertyChanged;
    private void NotifyPropertyChanged([CallerMemberName] string p = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
}

public class LineInfo
{
    public string Desc { get; }
    public LineSeries Series { get; }
    public List<DataPoint> Buffer { get; }

    public LineInfo(string desc, LineSeries series)
    {
        Desc   = desc;
        Series = series;
        Buffer = new List<DataPoint>(2000);
    }

    public void AddPoint(DateTime time, double val)
    {
        var pt = DateTimeAxis.CreateDataPoint(time, val);
        Buffer.Add(pt);

        if (Buffer.Count > 30000)
            Buffer.RemoveRange(0, Buffer.Count - 30000);

        Series.Points.Add(pt);
    }

    public void Clear()
    {
        Buffer.Clear();
        Series.Points.Clear();
    }
}