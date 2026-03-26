using System.Collections.ObjectModel;
using System.Net;
using GPMVVM.Models;
using GRC7S.Models;

namespace GRC7S.ViewModels;

public class AuthenticatorViewModel : AuthenticatorModel
{

    public int AuthTabIndex
    {
        get => Get<int>();
        set => Set(value);
    }

    public string IPString
    {
        get => Settings.PLCIP;
        set
        {
            if (!string.IsNullOrEmpty(value) && IPAddress.TryParse(value, out var ip))
            {
                Settings.PLCIP = ip.ToString();
                NotifyPropertyChanged();
            }
        }
    }

    /// <summary>系統參數</summary>
    public GlobalSettings Settings { get; }


  


    public AuthenticatorViewModel()
    {
        Settings = new GlobalSettings();
        Settings.Load(false);
        Settings.RegisterChanged();     

        PropertyChanged += (_, e) => {
            if (e.PropertyName == nameof(NowUser))
            {
                AuthTabIndex = 0;
            }
        };
    }
}