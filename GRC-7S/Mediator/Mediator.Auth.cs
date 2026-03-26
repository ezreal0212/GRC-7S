using System.Windows.Input;
using System.Windows.Threading;
using GPMVVM.Helpers;
using GPMVVM.Models;
using Serilog;
using GRC7S;
using GRC7S.Api;
using GRC7S.ViewModels;
using GRC7S.Views;


namespace GRC7S;

public partial class Mediator : ObservableObject
{
    public UserLevel CurrentUserLevel => User?.Level ?? UserLevel.Guest;

    public string LoginState
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }

    public User? User
    {
        get => Get<User>();
        private set
        {
            value ??= new User
            {
                Name     = "Guest",
                Password = "",
                Level    = UserLevel.Guest
            };

            Set(value);
            LoginState          = value.Name.Equals("Guest") ? "Login" : "Logout";
            RecipeVM.UserName  = value.Name;
            RecipeVM.UserLevel = value.Level;
            NotifyPropertyChanged(nameof(CurrentUserLevel));
        }
    }

    private DispatcherTimer? _idleTimer;
    private DateTime _lastActivityTime;
    private readonly TimeSpan _idleTimeout = TimeSpan.FromMinutes(5);
    private bool _isIdleMonitoringStarted = false;

    private void InitAuthVM()
    {
        AuthenticatorVM.NowUser = new User
        {
            Name     = "Guest",
            Password = "",
            Level    = UserLevel.Guest
        };

        User = AuthenticatorVM.NowUser;

        AuthenticatorVM.Settings.PropertyChanged += (s, e) => {
            switch (e.PropertyName)
            {
                case nameof(GlobalSettings.PLCIP):
                    DialogVM.Show(new Dictionary<Language, string>
                                                                              {
                                                                                  { Language.TW, "系統設定變更，請重新啟動程式！" },
                                                                                  { Language.CHS, "系统设定变更，请重新启动程序！" },
                                                                                  { Language.EN, "System settings changed, please restart the program." }
                                                                              });
                    break;



                case nameof(GlobalSettings.Lng):
                    Language = AuthenticatorVM.Settings.Lng;
                    break;
            }
        };

        AuthenticatorVM.PropertyChanged += (s, e) => {
            if (e.PropertyName == nameof(AuthenticatorViewModel.NowUser))
            {
                User                = AuthenticatorVM.NowUser;
                Extension.IsGodMode = User?.Level >= UserLevel.Administrator;

                // 切使用者 看要不要開 超過多久自動登出
                //CheckIdleMonitoringByUserLevel();
            }

            if (e.PropertyName == nameof(GlobalSettings.ApiBaseUrl))
            {
                APIClient = new ApiClient(AuthenticatorVM.Settings, _EAPRecordDB);
            }
        };
    }

    // 根據使用者等級決定是否啟動閒置監控
    private void CheckIdleMonitoringByUserLevel()
    {
        // 使用者等級 >= Operator (Level 2) 才需要監控
        if (User?.Level >= UserLevel.Manager)
        {
            StartIdleMonitoring();
        }
        else
        {
            StopIdleMonitoring();
        }
    }

    private void StartIdleMonitoring()
    {
        // 避免重複啟動
        if (_isIdleMonitoringStarted) return;

        _lastActivityTime = DateTime.Now;

        _idleTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _idleTimer.Tick += IdleTimer_Tick;
        _idleTimer.Start();

        InputManager.Current.PreProcessInput += OnGlobalInput;
        _isIdleMonitoringStarted = true;

        Log.Debug("閒置登出監控啟動 (使用者等級 >= Operator)");
    }

    private void StopIdleMonitoring()
    {
        if (!_isIdleMonitoringStarted) return;

        _idleTimer?.Stop();
        _idleTimer = null;

        InputManager.Current.PreProcessInput -= OnGlobalInput;
        _isIdleMonitoringStarted = false;

        Log.Debug("閒置登出監控停止 (使用者等級 < Operator)");
    }

    private void OnGlobalInput(object sender, PreProcessInputEventArgs e)
    {
        // 只有啟動監控時才處理
        if (!_isIdleMonitoringStarted) return;

        if (e.StagingItem.Input is MouseButtonEventArgs ||
            e.StagingItem.Input is MouseWheelEventArgs ||
            e.StagingItem.Input is KeyEventArgs ||
            e.StagingItem.Input is TouchEventArgs ||
            e.StagingItem.Input is StylusEventArgs)
        {
            _lastActivityTime = DateTime.Now;
        }
    }

    private void IdleTimer_Tick(object? sender, EventArgs e)
    {
        // 只有啟動監控時才檢查
        if (!_isIdleMonitoringStarted) return;

        if (DateTime.Now - _lastActivityTime > _idleTimeout)
        {
            // 超過 5 分鐘沒操作，登出到 Guest
            LogoutToGuest();
        }
    }

    private void LogoutToGuest()
    {
        // 停止監控（登出後等級會變 Guest，不需要監控）
        StopIdleMonitoring();

        // 使用 AuthenticatorVM 的 Logout 方法
        AuthenticatorVM.Logout.Execute(null);  // 或是 AuthenticatorVM.Logout()

        // 可以顯示提示訊息
        DialogVM.Show(new Dictionary<Language, string>
        {
            { Language.CHS, "因长时间无操作，已自动登出" },
        }, DialogMsgType.Normal);

        Log.Debug("閒置時間過長，自動登出");
    }

    // 手動登出時也要停止監控
    public void ManualLogout()
    {
        StopIdleMonitoring();
        AuthenticatorVM.Logout.Execute(null);
    }


}