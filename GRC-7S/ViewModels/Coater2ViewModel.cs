
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using GPMVVM.Helpers;
using GPMVVM.Models;
using GRC7S.Models;
using PLCService;
using Serilog;

namespace GRC7S.ViewModels;

public class Coater2ViewModel : ObservableObject //: Equipment
{
    public event Action<(EventType type, DateTime time, string note, string tag, object value, string plcTag )>? EventHappened;
    public event Action<MachineEvent>? ActionEvent;
    private readonly IDataBase<TemperatureRecord> _temperatureRecordDB;
    public ObservableCollection<DisplayItem> StatusPointList { get; } = new ObservableCollection<DisplayItem>();
    //public ObservableCollection<DisplayItem> StatusPointOthersList { get; } = new ObservableCollection<DisplayItem>();

    public Coater2DataModel Coater2Obj { get; }
    private Timer? _temperatureTimer;

    public Coater2ViewModel(IGate plcGate, int plcIndex, string plcTag, IDataBase<TemperatureRecord> temperatureRecordDB, (Dictionary<BitType, int> bits_shift, Dictionary<DataType, int> datas_shift) shift = new())
    {

        _temperatureRecordDB = temperatureRecordDB;
        Coater2Obj = new Coater2DataModel(plcGate, plcIndex, plcTag);
        InitStatusPoints();

        #region 註冊PLC連線事件
        Coater2Obj.ConnectionStatus.ValueChanged += status => { };
        #endregion

        #region 註冊PLC事件
        Coater2Obj.ValueChanged += (logType, data) => {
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
        //Coater2Obj.RecipeName                  = r.RecipeName;
        Coater2Obj.SubstrateWidth              = r.SubstrateWidthSV;
        Coater2Obj.PartNumber                  = r.PartNumberNameSV;
        Coater2Obj.InkName                     = r.InkNameSV;
       
        Coater2Obj.CoatingSpeed                = r.Coater2CoatingSpeed;
        Coater2Obj.CoatingTimes                = r.Coater2CoatingTimes;
        Coater2Obj.FeedingDropSpeed            = r.Coater2FeedingDownSpeed;
        Coater2Obj.InkWeightTolerance          = r.Coater2InkWeightTolerance;

        Coater2Obj.BladePressure1SV            = r.Coater2BladePressure1SV;
        Coater2Obj.BladePressure2SV            = r.Coater2BladePressure2SV;
        Coater2Obj.BladePressure3SV            = r.Coater2BladePressure3SV;
        Coater2Obj.BladePressure4SV            = r.Coater2BladePressure4SV;

        Coater2Obj.BakingTimeSV                = r.Coater2BakingTimeSV;
        Coater2Obj.OvenSV1                     = r.Coater2OvenSV1;
        Coater2Obj.OvenSV2                     = r.Coater2OvenSV2;
        Coater2Obj.OvenSV3                     = r.Coater2OvenSV3;
        Coater2Obj.OvenSV4                     = r.Coater2OvenSV4;
        Coater2Obj.OvenSV5                     = r.Coater2OvenSV5;
        Coater2Obj.OvenSV6                     = r.Coater2OvenSV6;
        Coater2Obj.OvenSV7                     = r.Coater2OvenSV7;
        Coater2Obj.OvenSV8                     = r.Coater2OvenSV8;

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
            
            Coater2Obj.SubstrateWidth     == r.SubstrateWidthSV &&
            Coater2Obj.CoatingSpeed       == r.Coater2CoatingSpeed &&
            Coater2Obj.CoatingTimes       == r.Coater2CoatingTimes &&
            Coater2Obj.FeedingDropSpeed   == r.Coater2FeedingDownSpeed &&
            Coater2Obj.BladePressure1SV   == r.Coater2BladePressure1SV &&
            Coater2Obj.BladePressure2SV   == r.Coater2BladePressure2SV &&
            Coater2Obj.BladePressure3SV   == r.Coater2BladePressure3SV &&
            Coater2Obj.BladePressure4SV   == r.Coater2BladePressure4SV &&
            Coater2Obj.InkWeightTolerance == r.Coater2InkWeightTolerance &&
            Coater2Obj.BakingTimeSV       == r.Coater2BakingTimeSV &&
            Coater2Obj.OvenSV1            == r.Coater2OvenSV1 &&
            Coater2Obj.OvenSV2            == r.Coater2OvenSV2 &&
            Coater2Obj.OvenSV3            == r.Coater2OvenSV3 &&
            Coater2Obj.OvenSV4            == r.Coater2OvenSV4 &&
            Coater2Obj.OvenSV5            == r.Coater2OvenSV5 &&
            Coater2Obj.OvenSV6            == r.Coater2OvenSV6 &&
            Coater2Obj.OvenSV7            == r.Coater2OvenSV7 &&
            Coater2Obj.OvenSV8            == r.Coater2OvenSV8;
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
        Coater2Obj.BakingTimeSV == r.Coater2BakingTimeSV &&
        Coater2Obj.OvenSV1 == r.Coater2OvenSV1 &&
        Coater2Obj.OvenSV2 == r.Coater2OvenSV2;

    }


    #region Temperature Record

    private void StartRecordTemperature()
    {
        _temperatureTimer = new Timer(_ => {


            try
            {
                if (Coater2Obj?.ConnectionStatus.CurrentValue == true)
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

        record.TemperatureList.Add(new TemperatureData("Coater2OvenPV1", Coater2Obj.OvenPV1.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater2OvenPV2", Coater2Obj.OvenPV2.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater2OvenPV3", Coater2Obj.OvenPV3.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater2OvenPV4", Coater2Obj.OvenPV4.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater2OvenPV5", Coater2Obj.OvenPV5.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater2OvenPV6", Coater2Obj.OvenPV6.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater2OvenPV7", Coater2Obj.OvenPV7.ToString()));
        record.TemperatureList.Add(new TemperatureData("Coater2OvenPV8", Coater2Obj.OvenPV8.ToString()));
        _temperatureRecordDB.Add(record);
    }

    #endregion

    private void InitStatusPoints()
    {
        var props = typeof(Coater2DataModel)
        .GetProperties(BindingFlags.Instance | BindingFlags.Public);

        foreach (var prop in props)
        {
            var bitAttr = prop.GetCustomAttribute<PLCBitAttribute>();
            if (bitAttr != null)
            {
                var address = $"{bitAttr.Type}{bitAttr.Position}";

                if (bitAttr.LogType == LogType.DataVariables)
                {
                    AddPoint(StatusPointList, address, prop.Name, prop.GetValue(Coater2Obj));
                }
                //else if (bitAttr.LogType == LogType.NormalData)
                //{
                //    AddPoint(StatusPointOthersList, address, prop.Name, prop.GetValue(Coater2Obj));
                //}

                continue;
            }

            var dataAttr = prop.GetCustomAttribute<PLCDataAttribute>();
            if (dataAttr != null)
            {
                var address = $"{dataAttr.DeviceType}{dataAttr.Position}";

                if (dataAttr.LogType == LogType.DataVariables)
                {
                    AddPoint(StatusPointList, address, prop.Name, prop.GetValue(Coater2Obj));
                }
                //else if (dataAttr.LogType == LogType.NormalData)
                //{
                //    AddPoint(StatusPointOthersList, address, prop.Name, prop.GetValue(Coater2Obj));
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

        var prop = typeof(Coater2DataModel).GetProperty(name);
        if (prop != null && prop.PropertyType == typeof(bool))
        {
            prop.SetValue(Coater2Obj, false);
        }
    }
    public void Dispose()
    {

    }


}

