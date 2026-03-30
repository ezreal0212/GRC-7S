
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using GPMVVM.Helpers;
using GPMVVM.Models;
using GRC7S.Models;
using PLCService;
using Serilog;

namespace GRC7S.ViewModels;

public class Coater3ViewModel : ObservableObject //: Equipment
{
    public event Action<(EventType type, DateTime time, string note, string tag, object value, string plcTag )>? EventHappened;
    public event Action<MachineEvent>? ActionEvent;
    private readonly IDataBase<TemperatureRecord> _temperatureRecordDB;
    public ObservableCollection<DisplayItem> StatusPointList { get; } = new ObservableCollection<DisplayItem>();
    //public ObservableCollection<DisplayItem> StatusPointOthersList { get; } = new ObservableCollection<DisplayItem>();

    public Coater3DataModel Coater3Obj { get; }
    private Timer? _temperatureTimer;

    public Coater3ViewModel(IGate plcGate, int plcIndex, string plcTag, IDataBase<TemperatureRecord> temperatureRecordDB, (Dictionary<BitType, int> bits_shift, Dictionary<DataType, int> datas_shift) shift = new())
    {

        _temperatureRecordDB = temperatureRecordDB;
        Coater3Obj = new Coater3DataModel(plcGate, plcIndex, plcTag);
        InitStatusPoints();

        #region 註冊PLC連線事件
        Coater3Obj.ConnectionStatus.ValueChanged += status => { };
        #endregion

        #region 註冊PLC事件
        Coater3Obj.ValueChanged += (logType, data) => {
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
        //Coater3Obj.RecipeName                  = r.RecipeName;
        Coater3Obj.SubstrateWidth              = r.SubstrateWidthSV;
        Coater3Obj.PartNumber                  = r.PartNumberNameSV;
        Coater3Obj.InkName                     = r.InkNameSV;
       
        Coater3Obj.CoatingSpeed                = r.Coater3CoatingSpeed;
        Coater3Obj.CoatingTimes                = r.Coater3CoatingTimes;
        Coater3Obj.FeedingDropSpeed            = r.Coater3FeedingDownSpeed;
        Coater3Obj.InkWeightTolerance          = r.Coater3InkWeightTolerance;

        Coater3Obj.BladePressure1SV            = r.Coater3BladePressure1SV;
        Coater3Obj.BladePressure2SV            = r.Coater3BladePressure2SV;
        Coater3Obj.BladePressure3SV            = r.Coater3BladePressure3SV;
        Coater3Obj.BladePressure4SV            = r.Coater3BladePressure4SV;

        Coater3Obj.BakingTimeSV                = r.Coater3BakingTimeSV;
        Coater3Obj.OvenSV1                     = r.Coater3OvenSV1;
        Coater3Obj.OvenSV2                     = r.Coater3OvenSV2;
        Coater3Obj.OvenSV3                     = r.Coater3OvenSV3;
        Coater3Obj.OvenSV4                     = r.Coater3OvenSV4;
        Coater3Obj.OvenSV5                     = r.Coater3OvenSV5;
        Coater3Obj.OvenSV6                     = r.Coater3OvenSV6;
        Coater3Obj.OvenSV7                     = r.Coater3OvenSV7;
        Coater3Obj.OvenSV8                     = r.Coater3OvenSV8;

        await Task.Delay(200);

        // 等 50 秒
        return await WaitForRecipeVerifyAsync(r, timeoutMs: 50_000);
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
            
            Coater3Obj.SubstrateWidth     == r.SubstrateWidthSV &&
            Coater3Obj.CoatingSpeed       == r.Coater3CoatingSpeed &&
            Coater3Obj.CoatingTimes       == r.Coater3CoatingTimes &&
            Coater3Obj.FeedingDropSpeed   == r.Coater3FeedingDownSpeed &&
            Coater3Obj.BladePressure1SV   == r.Coater3BladePressure1SV &&
            Coater3Obj.BladePressure2SV   == r.Coater3BladePressure2SV &&
            Coater3Obj.BladePressure3SV   == r.Coater3BladePressure3SV &&
            Coater3Obj.BladePressure4SV   == r.Coater3BladePressure4SV &&
            Coater3Obj.InkWeightTolerance == r.Coater3InkWeightTolerance &&
            Coater3Obj.BakingTimeSV       == r.Coater3BakingTimeSV &&
            Coater3Obj.OvenSV1            == r.Coater3OvenSV1 &&
            Coater3Obj.OvenSV2            == r.Coater3OvenSV2 &&
            Coater3Obj.OvenSV3            == r.Coater3OvenSV3 &&
            Coater3Obj.OvenSV4            == r.Coater3OvenSV4 &&
            Coater3Obj.OvenSV5            == r.Coater3OvenSV5 &&
            Coater3Obj.OvenSV6            == r.Coater3OvenSV6 &&
            Coater3Obj.OvenSV7            == r.Coater3OvenSV7 &&
            Coater3Obj.OvenSV8            == r.Coater3OvenSV8;
    }

    public async Task<bool> GCPWriteRecipe(PLCRecipe r)
    {

        await Task.Delay(200);

        // 等 15 秒
        return await WaitForGCPRecipeVerifyAsync(r, timeoutMs: 15_000);
    }

    private async Task<bool> WaitForGCPRecipeVerifyAsync(PLCRecipe r, int timeoutMs, int intervalMs = 300)
    {
        var sw = Stopwatch.StartNew();

        while (sw.ElapsedMilliseconds < timeoutMs)
        {
            if (VerifyGCPRecipe(r))
                return true;

            await Task.Delay(intervalMs);
        }

        return false;
    }

    private bool VerifyGCPRecipe(PLCRecipe r)
    {
        return
        Coater3Obj.BakingTimeSV == r.Coater3BakingTimeSV &&
        Coater3Obj.OvenSV1 == r.Coater3OvenSV1 &&
        Coater3Obj.OvenSV2 == r.Coater3OvenSV2;

    }


    #region Temperature Record

    private void StartRecordTemperature()
    {
        _temperatureTimer = new Timer(_ => {


            try
            {
                if (Coater3Obj?.ConnectionStatus.CurrentValue == true)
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

        record.TemperatureList.Add(new TemperatureData("Coater3OvenPV1", Coater3Obj.OvenPV1.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater3OvenPV2", Coater3Obj.OvenPV2.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater3OvenPV3", Coater3Obj.OvenPV3.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater3OvenPV4", Coater3Obj.OvenPV4.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater3OvenPV5", Coater3Obj.OvenPV5.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater3OvenPV6", Coater3Obj.OvenPV6.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater3OvenPV7", Coater3Obj.OvenPV7.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater3OvenPV8", Coater3Obj.OvenPV8.ToString()));
        _temperatureRecordDB.Add(record);
    }

    #endregion

    private void InitStatusPoints()
    {
        var props = typeof(Coater3DataModel)
        .GetProperties(BindingFlags.Instance | BindingFlags.Public);

        foreach (var prop in props)
        {
            var bitAttr = prop.GetCustomAttribute<PLCBitAttribute>();
            if (bitAttr != null)
            {
                var address = $"{bitAttr.Type}{bitAttr.Position}";

                if (bitAttr.LogType == LogType.DataVariables)
                {
                    AddPoint(StatusPointList, address, prop.Name, prop.GetValue(Coater3Obj));
                }
                //else if (bitAttr.LogType == LogType.NormalData)
                //{
                //    AddPoint(StatusPointOthersList, address, prop.Name, prop.GetValue(Coater3Obj));
                //}

                continue;
            }

            var dataAttr = prop.GetCustomAttribute<PLCDataAttribute>();
            if (dataAttr != null)
            {
                var address = $"{dataAttr.DeviceType}{dataAttr.Position}";

                if (dataAttr.LogType == LogType.DataVariables)
                {
                    AddPoint(StatusPointList, address, prop.Name, prop.GetValue(Coater3Obj));
                }
                //else if (dataAttr.LogType == LogType.NormalData)
                //{
                //    AddPoint(StatusPointOthersList, address, prop.Name, prop.GetValue(Coater3Obj));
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

        var prop = typeof(Coater3DataModel).GetProperty(name);
        if (prop != null && prop.PropertyType == typeof(bool))
        {
            prop.SetValue(Coater3Obj, false);
        }
    }
    public void Dispose()
    {

    }


}

