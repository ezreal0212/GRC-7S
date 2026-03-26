using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using GRC7S.Models;


namespace GRC7S.Views;
public class LogTypeTemplateSelector : DataTemplateSelector
{
    public Type DataType { get; set; }
    public DataTemplate OtherTemplate { get; set; }
    public DataTemplate Template { get; set; }

    public override DataTemplate SelectTemplate(object item, DependencyObject container) => item is LogEvent ev && container is FrameworkElement && ev.Value.GetType() == DataType ? Template : OtherTemplate;
}