using System.Collections.ObjectModel;
using System.Diagnostics;
using System.ServiceModel.Channels;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Xml.Linq;
using GPMVVM.Helpers;
using GPMVVM.Models;
using GPMVVM.Models.SECS;
using GRC7S.Models;
using Serilog;
using GRC7S.Api;


namespace GRC7S;

public partial class Mediator : ObservableObject
{

    public Coater1DataModel PLC1 => TotalPLCVM.Coater1VM.Coater1Obj;
    public Coater2DataModel PLC2 => TotalPLCVM.Coater2VM.Coater2Obj;
    public Coater3DataModel PLC3 => TotalPLCVM.Coater3VM.Coater3Obj;

   

    private Dictionary<MachineEvent, Action>? _actionHandlers;

    private readonly Queue<ProductInfo> _plc1Queue = new();
    private readonly Queue<ProductInfo> _plc2Queue = new();
    private readonly Queue<ProductInfo> _plc3Queue = new();

    private LotInfo? _plc1CurrentLot;
    private LotInfo? _plc2CurrentLot;
    private LotInfo? _plc3CurrentLot;

    public ObservableCollection<LotInfo> LotQueue { get; } = new ObservableCollection<LotInfo>();
    private readonly object _lock = new();

    private void InitPLCVM()
    {
        InitHandlersDic();

        TotalPLCVM.EventHappened += (E) => {
            var (type, time, note, tag, value, plcTag) = E;

            // 只紀錄 Alarm
            if (type != EventType.Alarm && type != EventType.Alert)
                return;

            var logevent = new LogEvent
            {
                AddedTime   = time,
                Type        = type,
                Description = note,
                TagCode     = tag,
                Value       = value,
                PLCTag      = plcTag
            };
            _ = LogVM.AddToDBAsync(logevent);

      
        };

        TotalPLCVM.ActionEvent += e => {
            if (_actionHandlers?.TryGetValue(e, out var action) == true)
                action();
        };
    }

    private void InitHandlersDic()
    {
        _actionHandlers = new()
    {
        { MachineEvent.PLC1PanelIn,  () => OnPanelIn(1) },
        { MachineEvent.PLC1PanelOut, () => OnPanelOut(1) },

        { MachineEvent.PLC2PanelIn,  () => OnPanelIn(2) },
        { MachineEvent.PLC2PanelOut, () => OnPanelOut(2) },

        { MachineEvent.PLC3PanelIn,  () => OnPanelIn(3) },
        { MachineEvent.PLC3PanelOut, () => OnPanelOut(3) },
    };
    }


    private void OnPanelIn(int station)
    {
        switch (station)
        {
            case 1: OnPLC1PanelIn(); break;
            case 2: OnPLC2PanelIn(); break;
            case 3: OnPLC3PanelIn(); break;
        }
    }

    private async void OnPanelOut(int station)
    {
        switch (station)
        {
            case 1: await OnPLC1PanelOut(); break;
            case 2: await OnPLC2PanelOut(); break;
            case 3: await OnPLC3PanelOut(); break;
        }
    }

    private void OnPLC1PanelIn()
    {
       
    }

    private async Task OnPLC1PanelOut()
    {
        
    }

    private async Task TrySwitchLotForPLC1(LotInfo finishedLot)
    {
        
    }

    private void OnPLC2PanelIn()
    {
      

    }

    private async Task OnPLC2PanelOut()
    {
      
    }

    private async Task TrySwitchLotForPLC2(LotInfo finishedLot)
    {
      
    }

    private void OnPLC3PanelIn()
    {
     
    }

    private async Task OnPLC3PanelOut()
    {
      
     
    }

    private async Task TrySwitchLotForPLC3(LotInfo finishedLot)
    {
       
    }

    private void OnUI(Action action)
    {
        var dispatcher = App.Current?.Dispatcher;
        if (dispatcher == null || dispatcher.CheckAccess())
            action();
        else
            dispatcher.Invoke(action);
    }

 
}