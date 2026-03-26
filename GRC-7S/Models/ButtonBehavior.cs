using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace GRC7S.Models;
public static class ButtonBehavior
{
    public static readonly DependencyProperty ClickIntervalProperty =
            DependencyProperty.RegisterAttached("ClickInterval",
                                                typeof(int),
                                                typeof(ButtonBehavior),
                                                new PropertyMetadata(0, OnClickIntervalChanged));

    public static int GetClickInterval(DependencyObject obj) => (int)obj.GetValue(ClickIntervalProperty);
    public static void SetClickInterval(DependencyObject obj, int value) => obj.SetValue(ClickIntervalProperty, value);

    private static void OnClickIntervalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Button button)
        {
            button.Click -= OnButtonClick;
            if ((int)e.NewValue > 0)
            {
                button.Click += OnButtonClick;
            }
        }
    }

    #region CooldownMode

    public static readonly DependencyProperty CooldownModeProperty =
        DependencyProperty.RegisterAttached(
            "CooldownMode",
            typeof(CooldownMode),
            typeof(ButtonBehavior),
            new PropertyMetadata(CooldownMode.Disable));

    public static CooldownMode GetCooldownMode(DependencyObject obj)
        => (CooldownMode)obj.GetValue(CooldownModeProperty);

    public static void SetCooldownMode(DependencyObject obj, CooldownMode value)
        => obj.SetValue(CooldownModeProperty, value);

    #endregion

  


    private static async void OnButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
            return;

        var interval = GetClickInterval(button);
        var mode = GetCooldownMode(button);

        switch (mode)
        {
            case CooldownMode.Disable:
                button.SetCurrentValue(UIElement.IsEnabledProperty, false);
                break;

            case CooldownMode.Silent:
                button.IsHitTestVisible = false;
                break;
        }

        try
        {
            await Task.Delay(interval);
        }
        finally
        {
            switch (mode)
            {
                case CooldownMode.Disable:
                    button.ClearValue(UIElement.IsEnabledProperty);
                    break;

                case CooldownMode.Silent:
                    button.ClearValue(UIElement.IsHitTestVisibleProperty);
                    break;
            }
        }
    }
}

public enum CooldownMode
{
    Disable,
    Silent
}