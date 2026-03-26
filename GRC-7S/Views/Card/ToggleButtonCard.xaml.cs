using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace GRC7S.Views
{
    public partial class ToggleButtonCard : UserControl
    {
        public ToggleButtonCard()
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
            DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(ToggleButtonCard));

        // Enabled
        public bool IsEnabledCard
        {
            get => (bool)GetValue(IsEnabledCardProperty);
            set => SetValue(IsEnabledCardProperty, value);
        }

        public static readonly DependencyProperty IsEnabledCardProperty =
            DependencyProperty.Register(nameof(IsEnabledCard), typeof(bool), typeof(ToggleButtonCard), new PropertyMetadata(true));

        // Toggle state
        public bool IsOn
        {
            get => (bool)GetValue(IsOnProperty);
            set => SetValue(IsOnProperty, value);
        }

        public static readonly DependencyProperty IsOnProperty =
            DependencyProperty.Register(nameof(IsOn), typeof(bool), typeof(ToggleButtonCard));

        // Text ON
        public string OnText
        {
            get => (string)GetValue(OnTextProperty);
            set => SetValue(OnTextProperty, value);
        }

        public static readonly DependencyProperty OnTextProperty =
            DependencyProperty.Register(nameof(OnText), typeof(string), typeof(ToggleButtonCard));

        // Text OFF
        public string OffText
        {
            get => (string)GetValue(OffTextProperty);
            set => SetValue(OffTextProperty, value);
        }

        public static readonly DependencyProperty OffTextProperty =
            DependencyProperty.Register(nameof(OffText), typeof(string), typeof(ToggleButtonCard));

        // ON Brush
        public Brush OnBrush
        {
            get => (Brush)GetValue(OnBrushProperty);
            set => SetValue(OnBrushProperty, value);
        }

        public static readonly DependencyProperty OnBrushProperty =
            DependencyProperty.Register(nameof(OnBrush), typeof(Brush), typeof(ToggleButtonCard),
                new PropertyMetadata(Brushes.LimeGreen));

        // OFF Brush
        public Brush OffBrush
        {
            get => (Brush)GetValue(OffBrushProperty);
            set => SetValue(OffBrushProperty, value);
        }

        public static readonly DependencyProperty OffBrushProperty =
            DependencyProperty.Register(nameof(OffBrush), typeof(Brush), typeof(ToggleButtonCard),
                new PropertyMetadata(Brushes.Gray));

        // Click interval (防連點)
        public int ClickInterval
        {
            get => (int)GetValue(ClickIntervalProperty);
            set => SetValue(ClickIntervalProperty, value);
        }

        public static readonly DependencyProperty ClickIntervalProperty =
            DependencyProperty.Register(nameof(ClickInterval), typeof(int), typeof(ToggleButtonCard),
                new PropertyMetadata(1000));
    }
}
