using System.Linq.Expressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using GRC7S.Models;
using GPMVVM.Helpers;
using GPMVVM.Models;
using Serilog;

namespace GRC7S.ViewModels;

    public class TemperatureHistoryViewModel : ObservableObject
    {

        private enum ViewMode
        {
            Search,
            Realtime
        }

        private ViewMode _currentMode = ViewMode.Search;

        private DispatcherTimer _timer;
        private readonly IDataBase<TemperatureRecord> _temperatureRecordDB;



        public ICommand ButtonDefault { get; }
        public ICommand ButtonSearch { get; }


        public bool Standby
        {
            get => Get<bool>();
            set => Set(value);
        }

        public bool IsRealtime
        {
            get => Get<bool>();
            private set => Set(value);
        }

        public DateTime SearchDate
        {
            get => Get<DateTime>();
            set => Set(value);
        }

        public int SearchStartTime
        {
            get => Get<int>();
            set
            {
                Set(value);
                if (SearchEndTime < value)
                    SearchEndTime = value;
            }
        }

        public int SearchEndTime
        {
            get => Get<int>();
            set
            {
                Set(value);
                if (value < SearchStartTime)
                    SearchStartTime = value;
            }
        }

        private List<TemperatureRecord> _productRecordCollection = new();

        public IEnumerable<TemperatureRecord> ProductRecordCollection
        {
            get => _productRecordCollection.OrderByDescending(o => o.TimeStamp);
            private set
            {
                _productRecordCollection = value.ToList();
                NotifyPropertyChanged();
            }
        }

        public TemperatureChartViewModel MachineTemperatureChartViewModel { get; }


        public TemperatureHistoryViewModel(
            TemperatureChartViewModel temperatureChartViewModel,
            IDataBase<TemperatureRecord> temperatureRecordDB)
        {
            MachineTemperatureChartViewModel = temperatureChartViewModel;
            _temperatureRecordDB = temperatureRecordDB;

            Standby = true;
            IsRealtime = false;

            SearchDate = DateTime.Now.Date;
            SearchStartTime = 0;
            SearchEndTime = 24;

            ButtonSearch  = new RelayCommand(_ => SwitchToSearchMode());
            ButtonDefault = new RelayCommand(_ => SwitchToRealTimeMode());

            InitTimer();

            // 預設進來是 Search（當日）
            Refresh(ViewMode.Search);
        }

        private void SwitchToSearchMode()
        {
            StopRealtime();
            Refresh(ViewMode.Search);
        }

        private void SwitchToRealTimeMode()
        {
            StartRealtime();
            Refresh(ViewMode.Realtime);
        }



        private void Refresh(ViewMode mode)
        {
            Standby = false;
            _currentMode = mode;

            DateTime from, to;

            if (mode == ViewMode.Realtime)
            {
                to   = DateTime.Now;
                from = to.AddHours(-2);
            }
            else
            {
                from = SearchDate.Date.AddHours(SearchStartTime);
                to   = SearchDate.Date.AddHours(SearchEndTime);
            }

            Expression<Func<TemperatureRecord, bool>> expr =
                r => r.TimeStamp >= from && r.TimeStamp < to;

            Task.Run(() => {
                try
                {
                    var data = _temperatureRecordDB.Find(expr);

                    Application.Current.Dispatcher.BeginInvoke(() => {
                        ProductRecordCollection = data;

                        MachineTemperatureChartViewModel.ClearGraph();
                        MachineTemperatureChartViewModel.RestoreGraph(data);

                        // 只有 Realtime 才強制套用 Realtime X 軸
                        if (mode == ViewMode.Realtime)
                            MachineTemperatureChartViewModel.ForceRealtimeView();
                    });
                }
                catch (Exception ex)
                {
                    Log.Debug($"TemperatureHistory Refresh failed: {ex}");
                }
                finally
                {
                    Application.Current.Dispatcher.Invoke(() => Standby = true);
                }
            });
        }


        private void InitTimer()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(30)
            };

            _timer.Tick += (s, e) => {
                if (_currentMode != ViewMode.Realtime)
                    return;

                var latest = GetLatestRecord();
                if (latest != null)
                    MachineTemperatureChartViewModel.UpdateGraph(latest);
            };
        }

        private TemperatureRecord GetLatestRecord()
        {
            var since = DateTime.Now.AddMinutes(-5);
            return _temperatureRecordDB
                .Find(x => x.TimeStamp >= since)
                .OrderByDescending(x => x.TimeStamp)
                .FirstOrDefault();
        }


        private void StartRealtime()
        {
            IsRealtime = true;
            _timer.Start();
        
            MachineTemperatureChartViewModel.ForceRealtimeView();
        }

        private void StopRealtime()
        {
            IsRealtime = false;
            _timer.Stop();
        }

        public void Dispose()
        {
            _timer?.Stop();
        }

    }

