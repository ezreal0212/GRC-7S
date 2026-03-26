using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Xml.Linq;

using GPMVVM.Helpers;
using GPMVVM.Models;
using GRC7S.Models;
using PLCService;
using Serilog;
using GRC7S.Models;

namespace GRC7S.ViewModels;

public class TotalPLCViewModel 
{
    /// <summary>保持PLC Gate連線</summary>
    private readonly Timer _checker;
    public event Action<MachineEvent>? ActionEvent;
    public ObservableConcurrentQueue<LogEvent> QueueMessages { get; } = new();
    public event Action<( EventType type, DateTime time, string note, string tag, object value, string plcTag)>? EventHappened;

    public Coater1ViewModel Coater1VM { get; }
    public Coater2ViewModel Coater2VM { get; }
    public Coater3ViewModel Coater3VM { get; }


    public TotalPLCViewModel(IGate PLCGate, IDialogService dialog, IDataBase<TemperatureRecord> temperatureRecordDB)
    {
     
     
      
        Coater1VM = new Coater1ViewModel(PLCGate,
                                                    1,
                                                    "Coater1",
                                                    temperatureRecordDB,
                                                    (bits_shift: new Dictionary<BitType, int>
                                                                 {
                                                                     { BitType.B, 0 },
                                                                     { BitType.M, 0 },
                                                                     { BitType.S, 0 },
                                                                     { BitType.X, 0 },
                                                                     { BitType.Y, 0 }
                                                                 },
                                                     datas_shift: new Dictionary<DataType, int>
                                                                  {
                                                                      { DataType.D, 0 },
                                                                      { DataType.W, 0 }
                                                                  }));

        Coater2VM = new Coater2ViewModel(PLCGate,
                                                    2,
                                                    "Coater2",
                                                    temperatureRecordDB,
                                                    (bits_shift: new Dictionary<BitType, int>
                                                                 {
                                                                     { BitType.B, 0 },
                                                                     { BitType.M, 0 },
                                                                     { BitType.S, 0 },
                                                                     { BitType.X, 0 },
                                                                     { BitType.Y, 0 }
                                                                 },
                                                     datas_shift: new Dictionary<DataType, int>
                                                                  {
                                                                      { DataType.D, 0 },
                                                                      { DataType.W, 0 }
                                                                  }));


        Coater3VM = new Coater3ViewModel(PLCGate,
                                                    3,
                                                    "Coater3",
                                                    temperatureRecordDB,
                                                    (bits_shift: new Dictionary<BitType, int>
                                                                 {
                                                                     { BitType.B, 0 },
                                                                     { BitType.M, 0 },
                                                                     { BitType.S, 0 },
                                                                     { BitType.X, 0 },
                                                                     { BitType.Y, 0 }
                                                                 },
                                                     datas_shift: new Dictionary<DataType, int>
                                                                  {
                                                                      { DataType.D, 0 },
                                                                      { DataType.W, 0 }
                                                                  }));


        Coater1VM.EventHappened += e => EventHappened?.Invoke((e.type, e.time, e.note, e.tag, e.value, e.plcTag));
        Coater2VM.EventHappened += e => EventHappened?.Invoke((e.type, e.time, e.note, e.tag, e.value, e.plcTag));
        Coater3VM.EventHappened     += e => EventHappened?.Invoke((e.type, e.time, e.note, e.tag, e.value, e.plcTag));

        Coater1VM.ActionEvent += action => ActionEvent?.Invoke(action);
        Coater2VM.ActionEvent += action => ActionEvent?.Invoke(action);
        Coater3VM.ActionEvent     += action => ActionEvent?.Invoke(action);

        _checker = new Timer(_ =>
        {
            if (PLCGate.GateStatus.CurrentValue)
            {
          
            }
            else if (PLCGate.Connect(new Dictionary<string, string>
                                                      {
                                                          { "port", "5010" },
                                                          { "frame", "MC3E" }
                                                      }))
            {

                PLCGate.SetReadListsByDataModels(Coater1VM.Coater1Obj);
                PLCGate.SetReadListsByDataModels(Coater2VM.Coater2Obj);
                PLCGate.SetReadListsByDataModels(Coater3VM.Coater3Obj);
            }

            _checker?.Change(150, Timeout.Infinite);
        },
                      null,
                      Timeout.Infinite,
                      Timeout.Infinite);

       
   
    }

    public void StartPLCGate() => _checker.Change(0, Timeout.Infinite);

    public void InsertMessage(params LogEvent[] evs)
    {
        if (evs.Length == 0)
        {
            return;
        }

        evs.OrderBy(x => x.AddedTime)
           .ForEach(ev =>
           {
               if (ev.Type > EventType.StatusChanged)
               {
                   try
                   {
                       QueueMessages.Enqueue(ev);
                   }
                   catch
                   {
                       // ignored
                   }
               }
           });

        while (QueueMessages.Count > 50)
        {
            QueueMessages.TryDequeue(out _);
        }
    }
  
    public void Dispose()
    {
        _checker?.Dispose();
        Coater1VM?.Dispose();
        Coater2VM?.Dispose();
        Coater3VM?.Dispose();
    }
}