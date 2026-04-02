using GPMVVM.Helpers;
using GPMVVM.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using Serilog;
using GRC7S.Models;
using GRC7S.ViewModels;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace GRC7S.ViewModels
{
    public class EAPHistoryViewModel : ObservableObject
    {
     
        public GlobalDialogModel DialogVM { get; }

      
        private readonly IDataBase<EAPRecord> _EAPDB;

   

        //  查詢欄位 
        public DateTime Date1
        {
            get => Get<DateTime>();
            set
            {
                Set(value);
                FromTime = value;
            }
        }

        public DateTime Date2
        {
            get => Get<DateTime>();
            set
            {
                Set(value);
                ToTime = value;
            }
        }

        public DateTime FromTime
        {
            get => Get<DateTime>();
            set => Set(value);
        }

        public DateTime ToTime
        {
            get => Get<DateTime>();
            set => Set(value);
        }



        public bool Standby
        {
            get => Get<bool>();
            set => Set(value);
        }


        private ObservableCollection<EAPRecord> _eapRecordList = new();
        public ObservableCollection<EAPRecord> EAPRecordList
        {
            get => _eapRecordList;
            set
            {
                _eapRecordList = value;
                NotifyPropertyChanged();
            }
        }

        public EAPRecord SelectedRecord
        {
            get => Get<EAPRecord>();
            set
            {
                Set(value);
                NotifyPropertyChanged(nameof(FormattedJsonContent));
            }
        }

       
        // Command 
        public ICommand ExportProductHistoryCommand { get; }
        
        public ICommand ExportTemperatureCsvCommand { get; }

        public ICommand SearchCommand { get; }

        public ICommand TodayCommand { get; }
        public ICommand SubDayCommand { get; }
        public ICommand AddDayCommand { get; }

        public ICommand ThisWeekCommand { get; }
        public ICommand SubWeekCommand { get; }
        public ICommand AddWeekCommand { get; }

        public ICommand ThisMonthCommand { get; }
        public ICommand SubMonthCommand { get; }
        public ICommand AddMonthCommand { get; }


        public EAPHistoryViewModel(GlobalDialogModel dialog, IDataBase<EAPRecord> EAPRecordDB)
        {          
            DialogVM = dialog;
            _EAPDB   = EAPRecordDB;
         

            Standby          = true;
            // 預設查今天
            Date1            = DateTime.Today;
            Date2            = DateTime.Today.AddDays(1);   // 明天 00:00

            SearchCommand    = new RelayCommand(_ => Search());

            TodayCommand     = new RelayCommand(_ => SetToday());
            SubDayCommand    = new RelayCommand(_ => ShiftDay(-1));
            AddDayCommand    = new RelayCommand(_ => ShiftDay(+1));

            // Week 控制
            ThisWeekCommand  = new RelayCommand(_ => SetThisWeek());
            SubWeekCommand   = new RelayCommand(_ => ShiftWeek(-1));
            AddWeekCommand   = new RelayCommand(_ => ShiftWeek(1));

            // Month 控制
            ThisMonthCommand = new RelayCommand(_ => SetThisMonth());
            SubMonthCommand  = new RelayCommand(_ => ShiftMonth(-1));
            AddMonthCommand  = new RelayCommand(_ => ShiftMonth(1));

           

            // 初始先自動查一次
            Search();
        }



        //  Day 控制 
        private void SetToday()
        {
            Date1 = DateTime.Today;
            Date2 = DateTime.Today.AddDays(1);

            Search();
        }

        private void ShiftDay(int offset)
        {
            Date1 = Date1.AddDays(offset);
            Date2 = Date2.AddDays(offset);
        }

        //  Week 控制 
        private void SetThisWeek()
        {
            var today = DateTime.Today;
            int diff = (int)today.DayOfWeek;

            var monday = today.AddDays(-diff);
            var sunday = monday.AddDays(7);

            Date1 = monday;
            Date2 = sunday;

            Search();
        }

        private void ShiftWeek(int offset)
        {
            Date1 = Date1.AddDays(7 * offset);
            Date2 = Date2.AddDays(7 * offset);
        }

        //  Month 控制 
        private void SetThisMonth()
        {
            var first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var nextFirst = first.AddMonths(1);

            Date1 = first;
            Date2 = nextFirst;

            Search();
        }

        private void ShiftMonth(int offset)
        {
            Date1 = Date1.AddMonths(offset);
            Date2 = Date2.AddMonths(offset);
        }


        //這舊的 要等客戶給文件對照
        public string FormattedJsonContent
        {
            get
            {
                if (SelectedRecord?.JsonContent == null)
                    return string.Empty;

                try
                {
                    var jsonObj = JsonSerializer.Deserialize<JsonElement>(SelectedRecord.JsonContent);
                    var sb = new StringBuilder();

                    // 檢查是否有 data 和 paraList
                    if (jsonObj.TryGetProperty("data", out var data) &&
                        data.TryGetProperty("paraList", out var paraList) &&
                        paraList.ValueKind == JsonValueKind.Array)
                    {
                        sb.AppendLine("下發配方");
                        sb.AppendLine(new string('─', 20));

                        // 顯示配方基本資料
                        if (data.TryGetProperty("partnumber", out var partNumber))
                            sb.AppendLine($"料號／型號：{partNumber}");

                        if (data.TryGetProperty("pfCode", out var pfCode))
                            sb.AppendLine($"配方代碼：{pfCode}");

                        if (data.TryGetProperty("pfName", out var pfName))
                            sb.AppendLine($"配方名稱：{pfName}");

                        if (data.TryGetProperty("pfVersion", out var pfVersion))
                            sb.AppendLine($"配方版本：{pfVersion}");

                        if (data.TryGetProperty("formula", out var formula))
                            sb.AppendLine($"配方類型：{formula}");

                        sb.AppendLine();                     
                        sb.AppendLine("配方內容");
                        sb.AppendLine(new string('─', 20));

                        // 收集所有參數
                        var parameters = new List<(string pCode, string pValue)>();

                        foreach (var item in paraList.EnumerateArray())
                        {
                            if (item.TryGetProperty("pCode", out var pCode) &&
                                item.TryGetProperty("pValue", out var pValue))
                            {
                                parameters.Add((pCode.GetString(), pValue.GetString()));
                            }
                        }

                        // 依 pCode 順序顯示
                        foreach (var param in parameters.OrderBy(p => p.pCode))
                        {
                            // 使用對照表將 pCode 轉換成顯示名稱
                            string displayName = param.pCode switch
                            {
                                // 基本設定
                                "NT_GLTB_001" => "基板寬度",
                                "NT_GLTB_002" => "阻焊油墨型號",

                                // RC1 相關
                                "NT_GLTB_003" => "RC1 墨重誤差值",
                                "NT_GLTB_004" => "RC1 塗布次數",
                                "NT_GLTB_005" => "RC1 塗布速度",
                                "NT_GLTB_006" => "RC1 入料下降速度",
                                "NT_GLTB_007" => "RC1 塞孔刮刀壓力",
                                "NT_GLTB_008" => "RC1 烤箱溫度設定",
                                "NT_GLTB_026" => "RC1 塞孔次數",
                                "NT_GLTB_027" => "RC1 烘烤時間設定",

                                // RC2 相關
                                "NT_GLTB_009" => "RC2 墨重誤差值",
                                "NT_GLTB_010" => "RC2 塗布次數",
                                "NT_GLTB_012" => "RC2 塗布速度",
                                "NT_GLTB_013" => "RC2 入料下降速度",
                                "NT_GLTB_014" => "RC2 塞孔刮刀壓力",
                                "NT_GLTB_015" => "RC2 烤箱溫度設定",
                                "NT_GLTB_028" => "RC2 烘烤時間設定",

                                // RC3 相關
                                "NT_GLTB_016" => "RC3 墨重誤差值",
                                "NT_GLTB_018" => "RC3 塗布次數",
                                "NT_GLTB_020" => "RC3 塗布速度",
                                "NT_GLTB_021" => "RC3 入料下降速度",
                                "NT_GLTB_022" => "RC3 塞孔刮刀壓力",
                                "NT_GLTB_023" => "RC3 烘烤時間設定",
                                "NT_GLTB_024" => "RC3 烤箱溫度設定",

                                _ => param.pCode
                            };

                            sb.AppendLine($"{displayName}：{param.pValue}");
                        }
                    }
                    else
                    {
                        // 如果不是預期格式，回傳原本的 JSON
                        return JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions
                        {
                            WriteIndented = true,
                            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                        });
                    }

                    return sb.ToString();
                }
                catch (Exception ex)
                {
                    Log.Debug($"解析錯誤{ex}");
                    return $"原始內容：{SelectedRecord.JsonContent}";
                }
            }
        }

        //  查詢功能
        public void Search()
        {
            Standby = false;
            var toDate = Date2.Date.AddDays(1);  //加上當天

            Expression<Func<EAPRecord, bool>> expr =
                x =>
                   // (string.IsNullOrEmpty(SearchBarcodeId) ||
                   //Regex.IsMatch(
                   //      x.BarcodeId,
                   //      SearchBarcodeId,
                   //      RegexOptions.IgnoreCase
                   //  )) &&
                    //(string.IsNullOrEmpty(SearchLotId)   || x.LotId.ToLower().Contains(SearchLotId)) &&
                    x.TimeStamp >= FromTime &&
                    x.TimeStamp < toDate;

            Task.Run(() => {
                try
                {
                    var data = _EAPDB
                    .Find(expr)
                    .OrderByDescending(x => x.TimeStamp);

                    Application.Current.Dispatcher.Invoke(() => {
                        EAPRecordList.Clear();
                        foreach (var item in data)
                            EAPRecordList.Add(item);

                        SelectedRecord = EAPRecordList.FirstOrDefault();
                    });
                }
                catch (Exception ex)
                {
                    Log.Debug($"ProductHistory Failed: {ex}");
                }
                finally
                {
                    Application.Current.Dispatcher.Invoke(() => Standby = true);
                }
            });
        }


    }
}

