using System.IO;
using System.Windows.Input;
using GRC7S.Models;
using GPMVVM.Helpers;
using GPMVVM.Models;
using Serilog;

namespace GRC7S.ViewModels;

public class LogViewModel : DataCollectionByDate<LogEvent>
{
    public event Action<LogEvent>? LogAdded;

    public Language Language = Language.CHS;

    //TODO: 還沒做
    /// <summary>基於PLC站號的Filter</summary>
    public FilterGroup OvenFilter { get; }

    /// <summary>基於事件類型的Filter</summary>
    public FilterGroup TypeFilter { get; }

    /// <summary>輸出Excel報表</summary>
    public ICommand ToFileCommand { get; }

    //public AsyncCommand TodayAsyncCommand { get; }

    /// <summary>顯示的資料列表</summary>
    public IList<LogEvent>? ViewResults
    {
        get => Get<IList<LogEvent>>();
        set => Set(value);
    }

    public LogViewModel(IDataBase<LogEvent> db, IDialogService? dialog) : base(db)
    {

        //TodayAsyncCommand = new RelayCommand(_ =>
        //{
        //    Date1 = DateTime.Today;
        //});

        ToFileCommand = new AsyncCommand(async _ =>
                                         {
                                             var path = $"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\\EventLogs";
                                             if (await Task.Run(() => SaveToCSV(path)))
                                             {
                                                 dialog?.Show(new Dictionary<Language, string>
                                                              {
                                                                  { Language.TW, $"檔案已輸出至\n{path}" },
                                                                  { Language.CHS, $"档案已输出至\n{path}" },
                                                                  { Language.EN, $"The file has been output to\n{path}" }
                                                              },
                                                              TimeSpan.FromSeconds(6));
                                             }
                                         });
       
        ResultsChanged += e =>
                          {
                              if (e == null)
                              {
                                  return;
                              }

                              TypeFilter.Filter = e.Select(x => x.Type).Distinct().OrderBy(x => x).Select(x => new EqualFilter(x)).ToList();

                          
                              UpdateViewResult();
                          };

        BeginIndexChanged += _ => UpdateViewResult();

        EndIndexChanged += _ => UpdateViewResult();

        OvenFilter = new FilterGroup(UpdateViewResult);
        TypeFilter = new FilterGroup(UpdateViewResult);

    }

    private void UpdateViewResult()
    {
        if (Results == null || Results.Count == 0 || EndIndex < BeginIndex)
        {
            ViewResults = null;
        }
        else
        {
            var min = Math.Max(0, BeginIndex);
            var max = Math.Min(Results.Count - 1, EndIndex);

            ViewResults = Results.GetRange(min, max - min + 1)
                                 .Where(x => TypeFilter.Check(x.Type))
                                 .OrderByDescending(x => x.AddedTime)
                                 .ToList();
        }
    }

    /// <summary>新增至資料庫</summary>
    /// <param name="ev">紀錄資訊</param>
    /// <param name="UpdateResult">決定是否更新Ram Data</param>
    public async Task<bool> AddToDBAsync(LogEvent ev, bool UpdateResult = false)
    {
        try
        {
            if (!await DataCollection.AddAsync(ev))
            {
                return false;
            }
            LogAdded?.Invoke(ev);

            if (UpdateResult)
            {
                Results = await DataCollection.FindAsync(x => x.AddedTime >= Date1 && x.AddedTime < Date2.AddDays(1));
            }

            return true;
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "事件紀錄寫入資料庫失敗");
            return false;
        }
    }

    public bool SaveToCSV(string path)
    {
        Standby = false;

        if (!Directory.Exists(path))
        {
            try
            {
                Directory.CreateDirectory(path);
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "CSV輸出資料夾無法創建");

                return false;
            }
        }

        if (ViewResults != null                                                       &&
            typeof(LogEvent).GetProperty(nameof(LogEvent.AddedTime)) is { } addedTime &&
            typeof(LogEvent).GetProperty(nameof(LogEvent.Type)) is { } type           &&
            typeof(LogEvent).GetProperty(nameof(LogEvent.Value)) is { } value)
        {
            var fpath = $"{path}\\{DateTime.Now:yyyy-MM-dd-HH-mm-ss-fff}.csv";

            try
            {
                FastCSV.WriteFile(fpath,
                                  [
                                      addedTime.GetName(Language),
                                      type.GetName(Language),
                                      value.GetName(Language)
                                  ],
                                  ',',
                                  ViewResults,
                                  o =>
                                  [
                                      o.AddedTime.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                                      o.Type.ToString(),
                                      o.Value.ToString()
                                  ]);
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "輸出CSV失敗");

                return false;
            }
        }

        Standby = true;

        return true;
    }
}