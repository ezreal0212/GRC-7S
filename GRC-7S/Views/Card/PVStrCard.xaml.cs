using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GRC7S.Views
{
    public partial class PVStrCard : UserControl
    {
        public PVStrCard()
        {
            InitializeComponent();
            SetDefaultValues();
        }

        private void SetDefaultValues()
        {
            if (string.IsNullOrEmpty(Title))
                Title = "標題";

            if (string.IsNullOrEmpty(SetValue))
                SetValue = "0";

            if (string.IsNullOrEmpty(Value))
                Value = "0";

            if (string.IsNullOrEmpty(Unit))
                Unit = "";

            if (string.IsNullOrEmpty(SetValueLabel))
                SetValueLabel = "設定";

            if (string.IsNullOrEmpty(ValueLabel))
                ValueLabel = "實際";

            if (BorderBrush == null)
                BorderBrush = new SolidColorBrush(Colors.Black);


            // 設定值框框邊框
            if (SetValueBorderBrush == null)
                SetValueBorderBrush = new SolidColorBrush(Colors.Gray);

            // 實際值框框邊框
            if (ValueBorderBrush == null)
                ValueBorderBrush = new SolidColorBrush(Colors.Gray);

            //// 設定值背景 - 淡紅色 
            //if (SetValueBackground == null)
            //    SetValueBackground = new SolidColorBrush(Colors.LightSalmon); 

            //// 實際值背景 - 淡綠色 
            //if (ValueBackground == null)
            //    ValueBackground = new SolidColorBrush(Colors.LightBlue);



            if (TitleForeground == null)
                TitleForeground = new SolidColorBrush(Colors.Black);

            if (SetValueLabelForeground == null)
                SetValueLabelForeground = new SolidColorBrush(Colors.Black);

            if (SetValueForeground == null)
                SetValueForeground = new SolidColorBrush(Colors.Black);

            if (ValueLabelForeground == null)
                ValueLabelForeground = new SolidColorBrush(Colors.Black);

            if (ValueForeground == null)
                ValueForeground = new SolidColorBrush(Colors.Red); 

            if (UnitForeground == null)
                UnitForeground = new SolidColorBrush(Colors.Black);

           
        }

        // ========== 文字內容 ==========

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeof(PVStrCard),
                new PropertyMetadata("標題"));

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public static readonly DependencyProperty SetValueProperty =
            DependencyProperty.Register("SetValue", typeof(string), typeof(PVStrCard),
                new PropertyMetadata("0"));

        public string SetValue
        {
            get { return (string)GetValue(SetValueProperty); }
            set { SetValue(SetValueProperty, value); }
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(string), typeof(PVStrCard),
                new PropertyMetadata("0"));

        public string Value
        {
            get { return (string)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public static readonly DependencyProperty UnitProperty =
            DependencyProperty.Register("Unit", typeof(string), typeof(PVStrCard),
                new PropertyMetadata(""));

        public string Unit
        {
            get { return (string)GetValue(UnitProperty); }
            set { SetValue(UnitProperty, value); }
        }

        // ========== 文字標籤 ==========

        public static readonly DependencyProperty SetValueLabelProperty =
            DependencyProperty.Register("SetValueLabel", typeof(string), typeof(PVStrCard),
                new PropertyMetadata("設定"));

        public string SetValueLabel
        {
            get { return (string)GetValue(SetValueLabelProperty); }
            set { SetValue(SetValueLabelProperty, value); }
        }

        public static readonly DependencyProperty ValueLabelProperty =
            DependencyProperty.Register("ValueLabel", typeof(string), typeof(PVStrCard),
                new PropertyMetadata("實際"));

        public string ValueLabel
        {
            get { return (string)GetValue(ValueLabelProperty); }
            set { SetValue(ValueLabelProperty, value); }
        }

        // ========== 顯示控制 ==========

        public static readonly DependencyProperty ShowSetValueProperty =
            DependencyProperty.Register("ShowSetValue", typeof(bool), typeof(PVStrCard),
                new PropertyMetadata(true));

        public bool ShowSetValue
        {
            get { return (bool)GetValue(ShowSetValueProperty); }
            set { SetValue(ShowSetValueProperty, value); }
        }

        public static readonly DependencyProperty ShowUnitProperty =
            DependencyProperty.Register("ShowUnit", typeof(bool), typeof(PVStrCard),
                new PropertyMetadata(true));

        public bool ShowUnit
        {
            get { return (bool)GetValue(ShowUnitProperty); }
            set { SetValue(ShowUnitProperty, value); }
        }

        public static readonly DependencyProperty UseShadowProperty =
            DependencyProperty.Register("UseShadow", typeof(bool), typeof(PVStrCard),
                new PropertyMetadata(true));

        public bool UseShadow
        {
            get { return (bool)GetValue(UseShadowProperty); }
            set { SetValue(UseShadowProperty, value); }
        }

        // ========== 外觀樣式 ==========

        public static readonly DependencyProperty BackgroundProperty =
            DependencyProperty.Register("Background", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush Background
        {
            get { return (Brush)GetValue(BackgroundProperty); }
            set { SetValue(BackgroundProperty, value); }
        }

        public static readonly DependencyProperty BorderBrushProperty =
            DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));



        public Brush BorderBrush
        {
            get { return (Brush)GetValue(BorderBrushProperty); }
            set { SetValue(BorderBrushProperty, value); }
        }

        public static readonly DependencyProperty BorderThicknessProperty =
            DependencyProperty.Register("BorderThickness", typeof(int), typeof(PVStrCard),
                new PropertyMetadata(2));

        public int BorderThickness
        {
            get { return (int)GetValue(BorderThicknessProperty); }
            set { SetValue(BorderThicknessProperty, value); }
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register("CornerRadius", typeof(int), typeof(PVStrCard),
                new PropertyMetadata(5));



        public int CornerRadius
        {
            get { return (int)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        public static readonly DependencyProperty MarginProperty =
            DependencyProperty.Register("Margin", typeof(int), typeof(PVStrCard),
                new PropertyMetadata(5));

        public int Margin
        {
            get { return (int)GetValue(MarginProperty); }
            set { SetValue(MarginProperty, value); }
        }

        public static readonly DependencyProperty PaddingProperty =
            DependencyProperty.Register("Padding", typeof(int), typeof(PVStrCard),
                new PropertyMetadata(5));

        public int Padding
        {
            get { return (int)GetValue(PaddingProperty); }
            set { SetValue(PaddingProperty, value); }
        }

        // ========== 標題樣式 ==========

        public static readonly DependencyProperty TitleFontSizeProperty =
            DependencyProperty.Register("TitleFontSize", typeof(double), typeof(PVStrCard),
                new PropertyMetadata(18.0));

        public double TitleFontSize
        {
            get { return (double)GetValue(TitleFontSizeProperty); }
            set { SetValue(TitleFontSizeProperty, value); }
        }

        public static readonly DependencyProperty TitleForegroundProperty =
            DependencyProperty.Register("TitleForeground", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush TitleForeground
        {
            get { return (Brush)GetValue(TitleForegroundProperty); }
            set { SetValue(TitleForegroundProperty, value); }
        }

        // ========== 設定值樣式 ==========

        public static readonly DependencyProperty SetValueBorderBrushProperty =
            DependencyProperty.Register("SetValueBorderBrush", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush SetValueBorderBrush
        {
            get { return (Brush)GetValue(SetValueBorderBrushProperty); }
            set { SetValue(SetValueBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty SetValueBackgroundProperty =
            DependencyProperty.Register("SetValueBackground", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush SetValueBackground
        {
            get { return (Brush)GetValue(SetValueBackgroundProperty); }
            set { SetValue(SetValueBackgroundProperty, value); }
        }

        public static readonly DependencyProperty SetValueFontSizeProperty =
            DependencyProperty.Register("SetValueFontSize", typeof(double), typeof(PVStrCard),
                new PropertyMetadata(26.0));

        public double SetValueFontSize
        {
            get { return (double)GetValue(SetValueFontSizeProperty); }
            set { SetValue(SetValueFontSizeProperty, value); }
        }

        public static readonly DependencyProperty SetValueForegroundProperty =
            DependencyProperty.Register("SetValueForeground", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush SetValueForeground
        {
            get { return (Brush)GetValue(SetValueForegroundProperty); }
            set { SetValue(SetValueForegroundProperty, value); }
        }

        public static readonly DependencyProperty SetValueLabelForegroundProperty =
            DependencyProperty.Register("SetValueLabelForeground", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush SetValueLabelForeground
        {
            get { return (Brush)GetValue(SetValueLabelForegroundProperty); }
            set { SetValue(SetValueLabelForegroundProperty, value); }
        }

        // ========== 實際值樣式 ==========
        public static readonly DependencyProperty ValueBorderBrushProperty =
            DependencyProperty.Register("ValueBorderBrush", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush ValueBorderBrush
        {
            get { return (Brush)GetValue(ValueBorderBrushProperty); }
            set { SetValue(ValueBorderBrushProperty, value); }
        }


        public static readonly DependencyProperty ValueBackgroundProperty =
            DependencyProperty.Register("ValueBackground", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush ValueBackground
        {
            get { return (Brush)GetValue(ValueBackgroundProperty); }
            set { SetValue(ValueBackgroundProperty, value); }
        }

        public static readonly DependencyProperty ValueFontSizeProperty =
            DependencyProperty.Register("ValueFontSize", typeof(double), typeof(PVStrCard),
                new PropertyMetadata(26.0));

        public double ValueFontSize
        {
            get { return (double)GetValue(ValueFontSizeProperty); }
            set { SetValue(ValueFontSizeProperty, value); }
        }

        public static readonly DependencyProperty ValueForegroundProperty =
            DependencyProperty.Register("ValueForeground", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush ValueForeground
        {
            get { return (Brush)GetValue(ValueForegroundProperty); }
            set { SetValue(ValueForegroundProperty, value); }
        }

        public static readonly DependencyProperty ValueLabelForegroundProperty =
            DependencyProperty.Register("ValueLabelForeground", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush ValueLabelForeground
        {
            get { return (Brush)GetValue(ValueLabelForegroundProperty); }
            set { SetValue(ValueLabelForegroundProperty, value); }
        }

        // ========== 單位樣式 ==========

        public static readonly DependencyProperty UnitFontSizeProperty =
            DependencyProperty.Register("UnitFontSize", typeof(double), typeof(PVStrCard),
                new PropertyMetadata(14.0));

        public double UnitFontSize
        {
            get { return (double)GetValue(UnitFontSizeProperty); }
            set { SetValue(UnitFontSizeProperty, value); }
        }

        public static readonly DependencyProperty UnitForegroundProperty =
            DependencyProperty.Register("UnitForeground", typeof(Brush), typeof(PVStrCard),
                new PropertyMetadata(null));

        public Brush UnitForeground
        {
            get { return (Brush)GetValue(UnitForegroundProperty); }
            set { SetValue(UnitForegroundProperty, value); }
        }
    }
}