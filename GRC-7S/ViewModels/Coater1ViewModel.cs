
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using GPMVVM.Helpers;
using GPMVVM.Models;
using GRC7S.Models;
using MongoDB.Driver;
using PLCService;
using Serilog;
using GRC7S.Models;



namespace GRC7S.ViewModels;

public class Coater1ViewModel : ObservableObject //: Equipment
{
    public event Action<(EventType type, DateTime time, string note, string tag, object value, string plcTag )>? EventHappened;
    public event Action<MachineEvent>? ActionEvent;

    private readonly IDataBase<TemperatureRecord> _temperatureRecordDB;
    public ObservableCollection<DisplayItem> StatusPointList { get; } = new ObservableCollection<DisplayItem>();
    //public ObservableCollection<DisplayItem> StatusPointOthersList { get; } = new ObservableCollection<DisplayItem>();

    public Coater1DataModel Coater1Obj { get; }

    private Timer? _temperatureTimer;

    public Coater1ViewModel(IGate plcGate, int plcIndex, string plcTag, IDataBase<TemperatureRecord> temperatureRecordDB, (Dictionary<BitType, int> bits_shift, Dictionary<DataType, int> datas_shift) shift = new())
    {

        _temperatureRecordDB = temperatureRecordDB;

        Coater1Obj = new Coater1DataModel(plcGate, plcIndex, plcTag);
        InitStatusPoints();

        #region 註冊PLC連線事件
        Coater1Obj.ConnectionStatus.ValueChanged += status => { };
        #endregion

        #region 註冊PLC事件
        Coater1Obj.ValueChanged += (logType, data) => {
            var (name, value, oldvalue, type, Subscriptions, SubPosition) = data;

            //if (logType == LogType.NormalData)
            //{
            //    UpdatePointValue(StatusPointOthersList, name, value);
            //}
            //else
            
            if (logType == LogType.DataVariables)
            {
                UpdatePointValue(StatusPointList, name, value);
            }

            object normalizedType = type!;
        
            if (type is BitType bitType)
            {
                normalizedType = bitType;
            }         
            else if (type is DataType dataType)
            {
                normalizedType = dataType;
            }

            if (oldvalue is bool oldVal &&
                value is bool newVal &&
                !oldVal && newVal)
            {
                if (value is true)
                {
                    switch (name)
                    {
            
                        default:
                            break;
                    }
                }
            }

            


            var nowtime = DateTime.Now;
            var typeTmp = logType switch
            {
                LogType.NormalData         => EventType.Normal,
                LogType.CustomData         => EventType.StatusChanged,
                LogType.RecipeSet          => EventType.RecipeChanged,
                LogType.StatusVariables    => EventType.StatusChanged,
                LogType.EquipmentConstants => EventType.StatusChanged,
                LogType.DataVariables      => EventType.StatusChanged,
                LogType.Alert              => EventType.Alert,
                LogType.Alarm              => EventType.Alarm,
                LogType.Trigger            => EventType.Trigger,
                _                          => EventType.None
            };
            var eventval =
                                           (
                                               typeTmp, nowtime, name,
                                               $"{normalizedType!}{Subscriptions!.First()}{(SubPosition > -1 ? $"-{SubPosition:X}" : string.Empty)}",
                                               value, plcTag
                                           );

            switch (logType)
            {
                case LogType.NormalData:
                case LogType.CustomData:
                case LogType.RecipeSet:
                case LogType.StatusVariables:                 
                case LogType.EquipmentConstants:
                case LogType.DataVariables:
                case LogType.Alert:                 
                case LogType.Alarm:
                case LogType.Trigger:
                    {
                    
                        EventHappened?.Invoke(eventval!);
                    }
                    break;
                default:
                    {
                    }
                    break;
            }
        };
        #endregion 註冊PLC事件
        StartRecordTemperature();
    }

    
    


    public async Task<bool> WriteRecipe(PLCRecipe r)
    {
        // 寫入參數
        Coater1Obj.RecipeName                  = r.RecipeName;
        Coater1Obj.SubstrateWidth      = r.SubstrateWidthSV;
        Coater1Obj.PartNumber          = r.PartNumberNameSV;
        Coater1Obj.InkName             = r.InkNameSV;
        Coater1Obj.PlugTimes           = r.Coater1PlugTimes;
        Coater1Obj.CoatingSpeed        = r.Coater1CoatingSpeed;
        Coater1Obj.CoatingTimes        = r.Coater1CoatingTimes;
        Coater1Obj.FeedingDropSpeed    = r.Coater1FeedingDownSpeed;
        Coater1Obj.InkWeightTolerance = r.Coater1InkWeightTolerance;

        Coater1Obj.BakingTimeSV       = r.Coater1BakingTimeSV;
        Coater1Obj.BladePressure1SV    = r.Coater1BladePressure1SV;
        Coater1Obj.BladePressure2SV    = r.Coater1BladePressure2SV;
        Coater1Obj.BladePressure3SV    = r.Coater1BladePressure3SV;
        Coater1Obj.BladePressure4SV    = r.Coater1BladePressure4SV;
        Coater1Obj.OvenSV1                     = r.Coater1OvenSV1;
        Coater1Obj.OvenSV2                     = r.Coater1OvenSV2;

        await Task.Delay(200);

        // 等 15 秒
        return await WaitForRecipeVerifyAsync(r, timeoutMs: 15_000);
    }


    private async Task<bool> WaitForRecipeVerifyAsync(PLCRecipe r, int timeoutMs, int intervalMs = 300)
    {
        var sw = Stopwatch.StartNew();

        while (sw.ElapsedMilliseconds < timeoutMs)
        {
            if (VerifyRecipe(r))
                return true;

            await Task.Delay(intervalMs);
        }

        return false;
    }



    private bool VerifyRecipe(PLCRecipe r)
    {
        return


            // 數值參數
            Coater1Obj.PlugTimes          == r.Coater1PlugTimes &&
            Coater1Obj.SubstrateWidth     == r.SubstrateWidthSV &&           
            Coater1Obj.CoatingSpeed       == r.Coater1CoatingSpeed &&
            Coater1Obj.CoatingTimes       == r.Coater1CoatingTimes &&
            Coater1Obj.FeedingDropSpeed   == r.Coater1FeedingDownSpeed &&
            Coater1Obj.BladePressure1SV   == r.Coater1BladePressure1SV &&
            Coater1Obj.BladePressure2SV   == r.Coater1BladePressure2SV &&
            Coater1Obj.BladePressure3SV   == r.Coater1BladePressure3SV &&
            Coater1Obj.BladePressure4SV   == r.Coater1BladePressure4SV &&
            Coater1Obj.InkWeightTolerance == r.Coater1InkWeightTolerance &&
            Coater1Obj.BakingTimeSV       == r.Coater1BakingTimeSV &&
            Coater1Obj.OvenSV1            == r.Coater1OvenSV1 &&
            Coater1Obj.OvenSV2            == r.Coater1OvenSV2;
    }


    #region Temperature Record

    private void StartRecordTemperature()
    {
        _temperatureTimer = new Timer(_ => {


            try
            {
                if (Coater1Obj?.ConnectionStatus.CurrentValue == true)
                {
                    RecordTemperature();
                }
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "Temperature logging failed");
            }

            _temperatureTimer?.Change(30000, Timeout.Infinite);
        }, null, 2000, Timeout.Infinite);
    }

    private void RecordTemperature()
    {
        var record = new TemperatureRecord
        {
            TimeStamp = DateTime.Now
        };

        record.TemperatureList.Add(new TemperatureData("Coater1OvenPV1", Coater1Obj.OvenPV1.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater1OvenPV2", Coater1Obj.OvenPV2.ToString()));
      

        _temperatureRecordDB.Add(record);
    }

    #endregion



    private void InitStatusPoints()
    {
        var props = typeof(Coater1DataModel)
        .GetProperties(BindingFlags.Instance | BindingFlags.Public);

        foreach (var prop in props)
        {
            var bitAttr = prop.GetCustomAttribute<PLCBitAttribute>();
            if (bitAttr != null)
            {
                var address = $"{bitAttr.Type}{bitAttr.Position}";

                if (bitAttr.LogType == LogType.DataVariables)
                {
                    AddPoint(StatusPointList, address, prop.Name, prop.GetValue(Coater1Obj));
                }
                //else if (bitAttr.LogType == LogType.NormalData)
                //{
                //    AddPoint(StatusPointOthersList, address, prop.Name, prop.GetValue(Coater1Obj));
                //}

                continue;
            }

            var dataAttr = prop.GetCustomAttribute<PLCDataAttribute>();
            if (dataAttr != null)
            {
                var address = $"{dataAttr.DeviceType}{dataAttr.Position}";

                if (dataAttr.LogType == LogType.DataVariables)
                {
                    AddPoint(StatusPointList, address, prop.Name, prop.GetValue(Coater1Obj));
                }
                //else if (dataAttr.LogType == LogType.NormalData)
                //{
                //    AddPoint(StatusPointOthersList, address, prop.Name, prop.GetValue(Coater1Obj));
                //}
            }
        }
    }

    private void AddPoint(
      ObservableCollection<DisplayItem> list,
      string address,
      string name,
      object? value)
    {
        var item = new DisplayItem
        {
            Name    = name,
            Value   = value?.ToString() ?? ""
        };

        list.Add(item);
    }


    private void UpdatePointValue(
      ObservableCollection<DisplayItem> list,
      string name,
      object value)
    {
        var item = list.FirstOrDefault(x => x.Name == name);
        if (item == null) return;

        item.Value = value?.ToString() ?? "";
    }

    private async void ClearTrigger(string name, int delayMs)
    {
        await Task.Delay(delayMs);

        var prop = typeof(Coater1DataModel).GetProperty(name);
        if (prop != null && prop.PropertyType == typeof(bool))
        {
            prop.SetValue(Coater1Obj, false);
        }
    }

    public void Dispose()
    {
       
    }

}