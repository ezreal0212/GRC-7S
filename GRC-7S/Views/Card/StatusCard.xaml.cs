using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GRC7S.Views
{
    public partial class StatusCard : UserControl
    {
        public StatusCard()
        {
            InitializeComponent();
            SetDefaultValues();
        }

        private void SetDefaultValues()
        {
            if (OffBackground == null)
                OffBackground = new SolidColorBrush(Colors.Red);

            if (OnBackground == null)
                OnBackground = new SolidColorBrush(Colors.LimeGreen);

            if (OffForeground == null)
                OffForeground = new SolidColorBrush(Colors.Black);

            if (OnForeground == null)
                OnForeground = new SolidColorBrush(Colors.Black);

            if (string.IsNullOrEmpty(OffText))
                OffText = "OFF";

            if (string.IsNullOrEmpty(OnText))
                OnText = "ON";

            if (MainTextFontSize == 0)
                MainTextFontSize = 16;
        }

        // ON/OFF 狀態
        public static readonly DependencyProperty IsOnProperty =
            DependencyProperty.Register("IsOn", typeof(bool), typeof(StatusCard),
                new PropertyMetadata(false));

        public bool IsOn
        {
            get { return (bool)GetValue(IsOnProperty); }
            set { SetValue(IsOnProperty, value); }
        }

        // OFF 時顯示的文字
        public static readonly DependencyProperty OffTextProperty =
            DependencyProperty.Register("OffText", typeof(string), typeof(StatusCard),
                new PropertyMetadata("OFF"));

        public string OffText
        {
            get { return (string)GetValue(OffTextProperty); }
            set { SetValue(OffTextProperty, value); }
        }

        // ON 時顯示的文字
        public static readonly DependencyProperty OnTextProperty =
            DependencyProperty.Register("OnText", typeof(string), typeof(StatusCard),
                new PropertyMetadata("ON"));

        public string OnText
        {
            get { return (string)GetValue(OnTextProperty); }
            set { SetValue(OnTextProperty, value); }
        }

        // OFF 背景色
        public static readonly DependencyProperty OffBackgroundProperty =
            DependencyProperty.Register("OffBackground", typeof(Brush), typeof(StatusCard),
                new PropertyMetadata(null));

        public Brush OffBackground
        {
            get { return (Brush)GetValue(OffBackgroundProperty); }
            set { SetValue(OffBackgroundProperty, value); }
        }

        // ON 背景色
        public static readonly DependencyProperty OnBackgroundProperty =
            DependencyProperty.Register("OnBackground", typeof(Brush), typeof(StatusCard),
                new PropertyMetadata(null));

        public Brush OnBackground
        {
            get { return (Brush)GetValue(OnBackgroundProperty); }
            set { SetValue(OnBackgroundProperty, value); }
        }

        // OFF 文字顏色
        public static readonly DependencyProperty OffForegroundProperty =
            DependencyProperty.Register("OffForeground", typeof(Brush), typeof(StatusCard),
                new PropertyMetadata(null));

        public Brush OffForeground
        {
            get { return (Brush)GetValue(OffForegroundProperty); }
            set { SetValue(OffForegroundProperty, value); }
        }

        // ON 文字顏色
        public static readonly DependencyProperty OnForegroundProperty =
            DependencyProperty.Register("OnForeground", typeof(Brush), typeof(StatusCard),
                new PropertyMetadata(null));

        public Brush OnForeground
        {
            get { return (Brush)GetValue(OnForegroundProperty); }
            set { SetValue(OnForegroundProperty, value); }
        }

        // 文字大小
        public static readonly DependencyProperty MainTextFontSizeProperty =
            DependencyProperty.Register("MainTextFontSize", typeof(double), typeof(StatusCard),
                new PropertyMetadata(16.0));

        public double MainTextFontSize
        {
            get { return (double)GetValue(MainTextFontSizeProperty); }
            set { SetValue(MainTextFontSizeProperty, value); }
        }
    }
}