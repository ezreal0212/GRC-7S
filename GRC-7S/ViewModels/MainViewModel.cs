using System.ComponentModel;
using System.Reflection;
using System.Windows.Threading;
using GPMVVM.Helpers;
using GPMVVM.Models;

namespace GRC7S.ViewModels;

public class MainViewModel : ObservableObject
{
    public event Action<Dispatcher?>? LoadedEvent;
    public event Func<Task>?          CheckClosing;
    public string                     Title          => Assembly.GetEntryAssembly()?.GetName().Name                   ?? "GP App";
    public string Version =>
      Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "1.0.0";
    public RelayCommand               ClosingCommand { get; }
    public RelayCommand               LoadedCommand  { get; }

    public int MainIdx
    {
        get => Get<int>();
        set => Set(value);
    }

    public MainViewModel()
    {
        LoadedCommand = new RelayCommand(e =>
                                                 LoadedEvent?.Invoke(e as Dispatcher));

        ClosingCommand = new RelayCommand(e =>
                                          {
                                              if (e is not CancelEventArgs ce)
                                              {
                                                  return;
                                              }

                                              ce.Cancel = true;

                                              if (CheckClosing != null)
                                              {
                                                  _ = CheckClosing.Invoke();
                                              }
                                          });
    }
}