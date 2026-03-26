using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC7S.Models;
public enum EventType
{
    None,
    Normal,        //一般事件
    StatusChanged, //狀態變化
    Trigger,       //觸發事件
    Operator,      //OP操作事件
    Alert,         //警告
    Alarm,         //警報事件
    SECSCommand,
    RecipeChanged
}

public enum PageId
{
    Product,
    Logs,
    ProductHistory,
    TemperatureHistory,
    RecipeControl,
    APIRecord,
    LotRecord
}

public enum MachineEvent
{
   
    PLC1PanelIn,  
    PLC1PanelOut,
    PLC2PanelIn,
    PLC2PanelOut,
    PLC3PanelIn,
    PLC3PanelOut,
    OvenIsClear,
   
}