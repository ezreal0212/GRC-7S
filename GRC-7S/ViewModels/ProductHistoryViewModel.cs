using System.Collections.ObjectModel;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using GRC7S.Models;
using GPMVVM.Helpers;
using GPMVVM.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using Serilog;
using GRC7S.ViewModels;
using GRC7S.Models;

namespace GRC7S.ViewModels
{
    public class ProductHistoryViewModel : ObservableObject
    {
     
        public GlobalDialogModel DialogVM { get; }

        private readonly IDataBase<ProductInfo> _productInfoDB;
        private readonly IDataBase<LotInfo> _lotInfoDB;
        private readonly IDataBase<TemperatureRecord> _temperatureRecordDB;

   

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

        public string SearchBarcodeId
        {
            get => Get<string>();
            set => Set(value);
        }

        public string SearchLotId
        {
            get => Get<string>();
            set => Set(value);
        }


        public bool Standby
        {
            get => Get<bool>();
            set => Set(value);
        }

     
        public ObservableCollection<DisplayItem> TemperatureDisplayList
        {
            get => Get<ObservableCollection<DisplayItem>>();
            set => Set(value);
        }

        public ObservableCollection<DisplayItem> PanelInfoDisplayList
        {
            get => Get<ObservableCollection<DisplayItem>>();
            set => Set(value);
        }



        private ObservableCollection<ProductInfo> _productList = new();
        public ObservableCollection<ProductInfo> ProductList
        {
            get => _productList;
            set
            {
                _productList = value;
                NotifyPropertyChanged();
            }
        }

        public ProductInfo SelectedProduct
        {
            get => Get<ProductInfo>();
            set
            {
                Set(value);

                if (value == null)
                {                
                    PanelInfoDisplayList   = new();
                    TemperatureDisplayList = new();
                    //LotInfoDisplayList     = new();
                  
                    return;
                }
       
                LoadTemperature(value);
                //LoadLotInfo(value.LotId);
           
            }
        }

       
        // Command 
        public ICommand ExportProductHistoryCommand { get; }
        public ICommand ShowProductTemperatureCommand { get; }
        public ICommand CloseTemperaturePopupCommand { get; }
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


        public ProductHistoryViewModel(GlobalDialogModel dialog, IDataBase<ProductInfo> productinfoDB, IDataBase<LotInfo> lotinfoDB, IDataBase<TemperatureRecord> temperatureRecordDB)
        {          
            DialogVM = dialog;
            _productInfoDB   = productinfoDB;
            _lotInfoDB       = lotinfoDB;
            _temperatureRecordDB = temperatureRecordDB;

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

            ExportProductHistoryCommand =
            new RelayCommand(_ => ExportProductHistoryListCsv());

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

        //  查詢功能
        public void Search()
        {
            Standby = false;

            Expression<Func<ProductInfo, bool>> expr =
                x =>
                   // (string.IsNullOrEmpty(SearchBarcodeId) ||
                   //Regex.IsMatch(
                   //      x.BarcodeId,
                   //      SearchBarcodeId,
                   //      RegexOptions.IgnoreCase
                   //  )) &&
                    //(string.IsNullOrEmpty(SearchLotId)   || x.LotId.ToLower().Contains(SearchLotId)) &&
                    x.StartTime >= FromTime &&
                    x.StartTime < ToTime;

            Task.Run(() => {
                try
                {
                    var data = _productInfoDB
                    .Find(expr)
                    .OrderByDescending(x => x.StartTime);

                    Application.Current.Dispatcher.Invoke(() => {
                        ProductList.Clear();
                        foreach (var item in data)
                            ProductList.Add(item);

                        SelectedProduct = ProductList.FirstOrDefault();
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


        private void ExportProductHistoryListCsv()
        {
            if (ProductList == null || ProductList.Count == 0)
            {
                DialogVM.Show( new Dictionary<Language, string>
            {
                { Language.EN, "No production history data to export." }
            },
            DialogMsgType.Normal);

            return;
            }

            Task.Run(() => {
                try
                {
                    var timeTag = DateTime.Now.ToString("yyyyMMddHHmmss");

                    var filePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"ProductHistory_{FromTime:yyyyMMdd}_{ToTime:yyyyMMdd}_{timeTag}.csv"
                );

                    var sb = new StringBuilder();

                    sb.AppendLine(
                        "BarcodeId,Recipe,StartTime,EndTime,IrPanelOutTime,Result,OutTemp,Speed," +
                        "LowerTemp1,LowerTemp2,LowerTemp3,LowerTemp4,LowerTemp5,LowerTemp6," +
                        "UpperTemp1,UpperTemp2,UpperTemp3,UpperTemp4,UpperTemp5,UpperTemp6"
                    );

                    foreach (var p in ProductList)
                    {
                        sb.AppendLine(string.Join(",",
                                      
                            p.StartTime.ToString("yyyy/MM/dd HH:mm:ss"),                           
                            p.EndTime?.ToString("yyyy/MM/dd HH:mm:ss") ?? "",                           
                            p.Result                        
                         
                        ));
                    }

                    File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

                    DialogVM.Show(new Dictionary<Language, string>
                    {
                        { Language.EN, $"Product history exported:\n{filePath}" }         
                    }, 
                    DialogMsgType.Normal);
                }
                catch (Exception ex)
                {
                    Log.Debug(ex, "Export ProductHistory list failed");
                }
            });
        }

        // 過濾出PV紀錄資料 顯示用
        private void LoadTemperature(ProductInfo p)
        {
            if (p == null)
            {
                TemperatureDisplayList = new();
                return;
            }

            TemperatureDisplayList = new ObservableCollection<DisplayItem>
            {
                  
                    new() { Name="温度1", Value=p.Coater1OvenPV1.ToString() },
                    new() { Name="温度2", Value=p.Coater1OvenPV2.ToString() },
                    

            };
        }

   
    }
}

