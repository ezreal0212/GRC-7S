using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace GRC7S.Views
{
    public partial class LampButtonCard : UserControl
    {
        public LampButtonCard()
        {
            InitializeComponent();
        }

        // Command
        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(LampButtonCard));

        // IsEnabled
        public bool IsEnabledCard
        {
            get => (bool)GetValue(IsEnabledCardProperty);
            set => SetValue(IsEnabledCardProperty, value);
        }

        public static readonly DependencyProperty IsEnabledCardProperty =
            DependencyProperty.Register(nameof(IsEnabledCard), typeof(bool), typeof(LampButtonCard),
                new PropertyMetadata(true));

        // 顯示文字
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(nameof(Text), typeof(string), typeof(LampButtonCard));

        // 燈號顏色
        public Brush LampBrush
        {
            get => (Brush)GetValue(LampBrushProperty);
            set => SetValue(LampBrushProperty, value);
        }

        public static readonly DependencyProperty LampBrushProperty =
            DependencyProperty.Register(nameof(LampBrush), typeof(Brush), typeof(LampButtonCard),
                new PropertyMetadata(Brushes.Gray));

        // Click Interval
        public int ClickInterval
        {
            get => (int)GetValue(ClickIntervalProperty);
            set => SetValue(ClickIntervalProperty, value);
        }

        public static readonly DependencyProperty ClickIntervalProperty =
            DependencyProperty.Register(nameof(ClickInterval), typeof(int), typeof(LampButtonCard),
                new PropertyMetadata(1000));
    }
}
