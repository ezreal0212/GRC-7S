using System.Windows.Media.Media3D;
using GPMVVM.Models;
using PLCService;

namespace GRC7S.Models;

public class Coater1DataModel : PLCDataProvider
{
    /// <summary> 油墨型號 </summary>
    [PLCData(DataType.D, 9000, 30, LogType.StatusVariables)]
    public string InkName
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }

    /// <summary> 料號 </summary>
    [PLCData(DataType.D, 9050, 30, LogType.StatusVariables)]
    public string PartNumber
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }

    /// <summary> 配方名稱 </summary>
    [PLCData(DataType.D, 9100, 30, LogType.StatusVariables)]
    public string RecipeName
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }

    #region GRC-7S 狀態點位

    /// <summary> 自動啟動中 </summary>
    [PLCBit(BitType.M, 211, LogType.StatusVariables)]
    public bool AUTO_STARTING
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary> 異常中 </summary>
    [PLCBit(BitType.M, 265, LogType.StatusVariables)]
    public bool IN_ABNORMAL
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary> 自動模式 </summary>
    [PLCBit(BitType.M, 201, LogType.StatusVariables)]
    public bool AUTO_MODE
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary> 手動模式 </summary>
    [PLCBit(BitType.M, 203, LogType.StatusVariables)]
    public bool MANUAL_MODE
    {
        get => Get<bool>();
        set => Set(value);
    }

    #endregion

    #region GCP-72A2 狀態點位

    /// <summary> 自動啟動中 </summary>
    [PLCBit(BitType.M, 2308, LogType.StatusVariables)]
    public bool GCP_AUTO_STARTING
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary> 自動模式 </summary>
    [PLCBit(BitType.M, 2300, LogType.StatusVariables)]
    public bool GCP_AUTO_MODE
    {
        get => Get<bool>();
        set => Set(value);
    }

    #endregion

    #region GRC-7S 製程資料

    /// <summary> 塗佈次數 (1-99) </summary>
    [PLCData(DataType.D, 220, LogType.StatusVariables)]
    public short CoatingTimes
    {
        get => Get<short>();
        set => Set(value);
    }

    /// <summary> 塗佈速度 (M/min /0.1) </summary>
    [PLCData(DataType.D, 221, 0.1, LogType.StatusVariables)]
    public double CoatingSpeed
    {
        get => Get<double>();
        set => Set(value);
    }


    /// <summary> 板面夾持距離 (0-20) </summary>
    [PLCData(DataType.D, 223, LogType.StatusVariables)]
    public short ClampDistance
    {
        get => Get<short>();
        set => Set(value);
    }

    /// <summary> 塞孔次數 </summary>
    [PLCData(DataType.D, 224, LogType.StatusVariables)]
    public short PlugTimes
    {
        get => Get<short>();
        set => Set(value);
    }

    /// <summary> 塗佈壓力 (-300~0 /0.01) </summary>
    [PLCData(DataType.D, 225, 0.01, LogType.StatusVariables)]
    public double CoatingPressure
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary> 拉料速度比 (-100~100) </summary>
    [PLCData(DataType.D, 226, LogType.StatusVariables)]
    public short PullingRatio
    {
        get => Get<short>();
        set => Set(value);
    }

    /// <summary> 基板厚度 (mm) </summary>
    [PLCData(DataType.D, 227, LogType.StatusVariables)]
    public short SubstrateThickness
    {
        get => Get<short>();
        set => Set(value);
    }

    /// <summary> 入料下降位置 (-60~0 mm) </summary>
    [PLCData(DataType.D, 228, LogType.StatusVariables)]
    public short FeedingDropPosition
    {
        get => Get<short>();
        set => Set(value);
    }

    /// <summary> 墨重設定 </summary>
    [PLCData(DataType.D, 262, 0.1, LogType.StatusVariables)]
    public double InkWeightSV
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary> 墨重誤差值 </summary>
    [PLCData(DataType.D, 263, 0.1, LogType.StatusVariables)]
    public double InkWeightTolerance
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary> 入料下降速度 (M/min /0.1) </summary>
    [PLCData(DataType.D, 230, 0.01, LogType.StatusVariables)]
    public double FeedingDropSpeed
    {
        get => Get<double>();
        set => Set(value);
    }


    /// <summary> 基板寬度 (480-530 mm) </summary>
    [PLCData(DataType.D, 233, LogType.StatusVariables)]
    public short SubstrateWidth
    {
        get => Get<short>();
        set => Set(value);
    }

    #endregion

    #region 刮刀壓力

    [PLCData(DataType.D, 100, 0.01, LogType.StatusVariables)]
    public double BladePressure1SV
    {
        get => Get<double>();
        set => Set(value);
    }

    [PLCData(DataType.D, 101, 0.01, LogType.StatusVariables)]
    public double BladePressure2SV
    {
        get => Get<double>();
        set => Set(value);
    }

    [PLCData(DataType.D, 102, 0.01, LogType.StatusVariables)]
    public double BladePressure3SV
    {
        get => Get<double>();
        set => Set(value);
    }

    [PLCData(DataType.D, 103, 0.01, LogType.StatusVariables)]
    public double BladePressure4SV
    {
        get => Get<double>();
        set => Set(value);
    }

    #endregion

    #region 重量與產量

    [PLCData(DataType.D, 150, 0.1, LogType.StatusVariables)]
    public double EmptyWeight
    {
        get => Get<double>();
        set => Set(value);
    }

    [PLCData(DataType.D, 151, 0.1, LogType.StatusVariables)]
    public double CoatedWeight
    {
        get => Get<double>();
        set => Set(value);
    }

    [PLCData(DataType.D, 152, 0.1, LogType.StatusVariables)]
    public double InkWeight
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary> 耗電量 (float /0.1) </summary>
    [PLCData(DataType.D, 1726, 0.1, LogType.DataVariables)]
    public float PowerConsumption
    {
        get => Get<float>();
        set => Set(value);
    }

    /// <summary> 今日產量 </summary>
    [PLCData(DataType.D, 702, LogType.DataVariables)]
    public int DailyOutput
    {
        get => Get<int>();
        set => Set(value);
    }

    /// <summary> 總產量 </summary>
    [PLCData(DataType.D, 704, LogType.DataVariables)]
    public int TotalOutput
    {
        get => Get<int>();
        set => Set(value);
    }

    #endregion

    #region GCP 溫度

    /// <summary> 烘烤時間 </summary>
    [PLCData(DataType.D, 2026, 0.1, LogType.DataVariables)]
    public double BakingTimeSV
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary> 第1段 OvenPV </summary>
    [PLCData(DataType.D, 2400, 0.1, LogType.StatusVariables)]
    public double OvenPV1
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary> 第2段 OvenPV </summary>
    [PLCData(DataType.D, 2401, 0.1, LogType.StatusVariables)]
    public double OvenPV2
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary> 第1段 OvenSV </summary>
    [PLCData(DataType.D, 2450, 0.1, LogType.StatusVariables)]
    public double OvenSV1
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary> 第2段 OvenSV </summary>
    [PLCData(DataType.D, 2451, 0.1, LogType.StatusVariables)]
    public double OvenSV2
    {
        get => Get<double>();
        set => Set(value);
    }

    #endregion


    // ==================== F 點位 (0 ~ 143) ====================
    [PLCBit(BitType.F, 0, LogType.Alarm)] public bool PLC1_F000 { get => Get<bool>(); set => Set(value); } // B(涂)涂布压轮左伸出未达定点(000)X7B
    [PLCBit(BitType.F, 1, LogType.Alarm)] public bool PLC1_F001 { get => Get<bool>(); set => Set(value); } // B(涂)涂布压轮右伸出未达定点(001)X7C
    [PLCBit(BitType.F, 2, LogType.Alarm)] public bool PLC1_F002 { get => Get<bool>(); set => Set(value); } // B(涂)涂布压轮左缩回未达定点(002)X7D
    [PLCBit(BitType.F, 3, LogType.Alarm)] public bool PLC1_F003 { get => Get<bool>(); set => Set(value); } // B(涂)涂布压轮右缩回未达定点(003)X7E
    [PLCBit(BitType.F, 4, LogType.Alarm)] public bool PLC1_F004 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪左夹板未达定点(004)X63
    [PLCBit(BitType.F, 5, LogType.Alarm)] public bool PLC1_F005 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪右夹板未达定点(005)X64
    [PLCBit(BitType.F, 6, LogType.Alarm)] public bool PLC1_F006 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪左放板未达定点(006)X61
    [PLCBit(BitType.F, 7, LogType.Alarm)] public bool PLC1_F007 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪右放板未达定点(007)X62
    [PLCBit(BitType.F, 8, LogType.Alarm)] public bool PLC1_F008 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪左侧夹板异常告知(008)X65
    [PLCBit(BitType.F, 9, LogType.Alarm)] public bool PLC1_F009 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪右侧夹板异常告知(009)X66
    [PLCBit(BitType.F, 10, LogType.Alarm)] public bool PLC1_F010 { get => Get<bool>(); set => Set(value); } // A(涂)塞孔刮刀压力异常(010)X75
    [PLCBit(BitType.F, 11, LogType.Alarm)] public bool PLC1_F011 { get => Get<bool>(); set => Set(value); } // B(涂)塞孔刮刀缩定点异常(011)X79+X7A
    [PLCBit(BitType.F, 12, LogType.Alarm)] public bool PLC1_F012 { get => Get<bool>(); set => Set(value); } // B(涂)涂布平台下方侦测SENSOR异常(012)X60
    [PLCBit(BitType.F, 13, LogType.Alarm)] public bool PLC1_F013 { get => Get<bool>(); set => Set(value); } // A(涂)涂布异常(013)X60
    [PLCBit(BitType.F, 14, LogType.Alarm)] public bool PLC1_F014 { get => Get<bool>(); set => Set(value); } // B(涂)左前油墨刮刀压力异常(014)X68
    [PLCBit(BitType.F, 15, LogType.Alarm)] public bool PLC1_F015 { get => Get<bool>(); set => Set(value); } // B(涂)右前油墨刮刀压力异常(015)X69
    [PLCBit(BitType.F, 16, LogType.Alarm)] public bool PLC1_F016 { get => Get<bool>(); set => Set(value); } // B(涂)左后油墨刮刀压力异常(016)X6A
    [PLCBit(BitType.F, 17, LogType.Alarm)] public bool PLC1_F017 { get => Get<bool>(); set => Set(value); } // B(涂)右后油墨刮刀压力异常(017)X6B
    [PLCBit(BitType.F, 18, LogType.Alarm)] public bool PLC1_F018 { get => Get<bool>(); set => Set(value); } // B(涂)转接旋臂马达INV.2异常(018)X74
    [PLCBit(BitType.F, 19, LogType.Alarm)] public bool PLC1_F019 { get => Get<bool>(); set => Set(value); } // B(涂)左涂布位移马达异常(019)
    [PLCBit(BitType.F, 20, LogType.Alarm)] public bool PLC1_F020 { get => Get<bool>(); set => Set(value); } // B(涂)右涂布位移马达异常(020)
    [PLCBit(BitType.F, 21, LogType.Alarm)] public bool PLC1_F021 { get => Get<bool>(); set => Set(value); } // B(涂)前涂布滚轮马达异常(021)
    [PLCBit(BitType.F, 22, LogType.Alarm)] public bool PLC1_F022 { get => Get<bool>(); set => Set(value); } // B(涂)拉料升降马达异常(022)
    [PLCBit(BitType.F, 23, LogType.Alarm)] public bool PLC1_F023 { get => Get<bool>(); set => Set(value); } // A(涂)主气压源压力异常(023)X6C
    [PLCBit(BitType.F, 24, LogType.Alarm)] public bool PLC1_F024 { get => Get<bool>(); set => Set(value); } // C(涂)拉料升降马达上极限(024)
    [PLCBit(BitType.F, 25, LogType.Alarm)] public bool PLC1_F025 { get => Get<bool>(); set => Set(value); } // C(涂)拉升降料马达下极限(025)
    [PLCBit(BitType.F, 26, LogType.Alarm)] public bool PLC1_F026 { get => Get<bool>(); set => Set(value); } // C(涂)左涂布滚轮位移后极限(026)
    [PLCBit(BitType.F, 27, LogType.Alarm)] public bool PLC1_F027 { get => Get<bool>(); set => Set(value); } // C(涂)右涂布滚轮位移后极限(027)
    [PLCBit(BitType.F, 28, LogType.Alarm)] public bool PLC1_F028 { get => Get<bool>(); set => Set(value); } // C(涂)涂布压轮左伸出未达定点(000)
    [PLCBit(BitType.F, 29, LogType.Alarm)] public bool PLC1_F029 { get => Get<bool>(); set => Set(value); } // C(涂)右涂布滚轮位移前极限(029)
    [PLCBit(BitType.F, 30, LogType.Alarm)] public bool PLC1_F030 { get => Get<bool>(); set => Set(value); } // C(涂)安全门1未关(030)X84
    [PLCBit(BitType.F, 31, LogType.Alarm)] public bool PLC1_F031 { get => Get<bool>(); set => Set(value); } // C(涂)安全门2未关(031)X85
    [PLCBit(BitType.F, 32, LogType.Alarm)] public bool PLC1_F032 { get => Get<bool>(); set => Set(value); } // C(涂)安全门未关3(032)X86
    [PLCBit(BitType.F, 33, LogType.Alarm)] public bool PLC1_F033 { get => Get<bool>(); set => Set(value); } // C(涂)紧急停止(1)开关压下(033)X81
    [PLCBit(BitType.F, 34, LogType.Alarm)] public bool PLC1_F034 { get => Get<bool>(); set => Set(value); } // C(涂)紧急停止(2)开关压下(034)X82
    [PLCBit(BitType.F, 35, LogType.Alarm)] public bool PLC1_F035 { get => Get<bool>(); set => Set(value); } // C(涂)紧急停止(3)开关压下(035)X83
    [PLCBit(BitType.F, 36, LogType.Alarm)] public bool PLC1_F036 { get => Get<bool>(); set => Set(value); } // C(涂)安全门复归要求(036)X84+X85+X86+X87
    [PLCBit(BitType.F, 37, LogType.Alarm)] public bool PLC1_F037 { get => Get<bool>(); set => Set(value); } // C(涂)紧急停止复归要求(037)X78+X81+X82+X83
    [PLCBit(BitType.F, 38, LogType.Alarm)] public bool PLC1_F038 { get => Get<bool>(); set => Set(value); } // A(涂)进料卡板异常(038)
    [PLCBit(BitType.F, 39, LogType.Alarm)] public bool PLC1_F039 { get => Get<bool>(); set => Set(value); } // B(涂)进料拍板马达异常(039)
    [PLCBit(BitType.F, 40, LogType.Alarm)] public bool PLC1_F040 { get => Get<bool>(); set => Set(value); } // B(涂)进料输送马达异常(040)XBE
    [PLCBit(BitType.F, 41, LogType.Alarm)] public bool PLC1_F041 { get => Get<bool>(); set => Set(value); } // B(涂)CC LINK通信异常(041)
    [PLCBit(BitType.F, 42, LogType.Alarm)] public bool PLC1_F042 { get => Get<bool>(); set => Set(value); } // B(涂)急停回路异常(042)X81+X82+X83
    [PLCBit(BitType.F, 43, LogType.Alarm)] public bool PLC1_F043 { get => Get<bool>(); set => Set(value); } // B(涂)PLC电池电力不足(043)
    [PLCBit(BitType.F, 44, LogType.Alarm)] public bool PLC1_F044 { get => Get<bool>(); set => Set(value); } // B(涂)后涂布滚轮马达异常(044)
    [PLCBit(BitType.F, 45, LogType.Alarm)] public bool PLC1_F045 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪SENSOR异常(045)X65,X66
    [PLCBit(BitType.F, 46, LogType.Alarm)] public bool PLC1_F046 { get => Get<bool>(); set => Set(value); } // C(涂)拉料夹爪机构前极限(046)
    [PLCBit(BitType.F, 47, LogType.Alarm)] public bool PLC1_F047 { get => Get<bool>(); set => Set(value); } // C(涂)拉料夹爪机构后极限(047)
    [PLCBit(BitType.F, 48, LogType.Alarm)] public bool PLC1_F048 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪机构马达异常(048)
    [PLCBit(BitType.F, 49, LogType.Alarm)] public bool PLC1_F049 { get => Get<bool>(); set => Set(value); } // B(涂)前秤重夹爪开爪未达定点(049)X8A
    [PLCBit(BitType.F, 50, LogType.Alarm)] public bool PLC1_F050 { get => Get<bool>(); set => Set(value); } // B(涂)前秤重夹爪夹持未达定点(050)X8B
    [PLCBit(BitType.F, 51, LogType.Alarm)] public bool PLC1_F051 { get => Get<bool>(); set => Set(value); } // B(涂)前秤重夹爪上升未达定点(051)X88
    [PLCBit(BitType.F, 52, LogType.Alarm)] public bool PLC1_F052 { get => Get<bool>(); set => Set(value); } // B(涂)前秤重夹爪下降未达定点(052)X89
    [PLCBit(BitType.F, 53, LogType.Alarm)] public bool PLC1_F053 { get => Get<bool>(); set => Set(value); } // B(涂)前秤重升降导轨夹未达定点(053)X9A
    [PLCBit(BitType.F, 54, LogType.Alarm)] public bool PLC1_F054 { get => Get<bool>(); set => Set(value); } // B(涂)前秤重升降导轨放未达定点(054)X9B
    [PLCBit(BitType.F, 55, LogType.Alarm)] public bool PLC1_F055 { get => Get<bool>(); set => Set(value); } // B(涂)拉料寻边机构寻板边异常(055)
    [PLCBit(BitType.F, 56, LogType.Alarm)] public bool PLC1_F056 { get => Get<bool>(); set => Set(value); } // B(涂)拉料寻边机构夹板SENSOR异常(056)
    [PLCBit(BitType.F, 57, LogType.Alarm)] public bool PLC1_F057 { get => Get<bool>(); set => Set(value); } // B(涂)左板面夹持机构寻边异常(057)
    [PLCBit(BitType.F, 58, LogType.Alarm)] public bool PLC1_F058 { get => Get<bool>(); set => Set(value); } // B(涂)右板面夹持机构寻边异常(058)
    [PLCBit(BitType.F, 59, LogType.Alarm)] public bool PLC1_F059 { get => Get<bool>(); set => Set(value); } // B(涂)左板面夹持机构夹板异常(059)X0AA
    [PLCBit(BitType.F, 60, LogType.Alarm)] public bool PLC1_F060 { get => Get<bool>(); set => Set(value); } // B(涂)右板面夹持机构夹板异常(060)X0AB
    [PLCBit(BitType.F, 61, LogType.Alarm)] public bool PLC1_F061 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪机构上升未达定点(061)X0A0
    [PLCBit(BitType.F, 62, LogType.Alarm)] public bool PLC1_F062 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹爪机构下降未达定点(062)X0A1
    [PLCBit(BitType.F, 63, LogType.Alarm)] public bool PLC1_F063 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹边机构夹板未达定点(063)X0A2+X0A3
    [PLCBit(BitType.F, 64, LogType.Alarm)] public bool PLC1_F064 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹边机构放板未达定点(064)X0A4+X0A5
    [PLCBit(BitType.F, 65, LogType.Alarm)] public bool PLC1_F065 { get => Get<bool>(); set => Set(value); } // C(涂)请检查油墨(065)
    [PLCBit(BitType.F, 66, LogType.Alarm)] public bool PLC1_F066 { get => Get<bool>(); set => Set(value); } // B(涂)板面寻边机构拉撑缩未达定点(066)X0AF
    [PLCBit(BitType.F, 67, LogType.Alarm)] public bool PLC1_F067 { get => Get<bool>(); set => Set(value); } // C(涂)左板面夹持机构前极限(067)
    [PLCBit(BitType.F, 68, LogType.Alarm)] public bool PLC1_F068 { get => Get<bool>(); set => Set(value); } // C(涂)左板面夹持机构后极限(068)
    [PLCBit(BitType.F, 69, LogType.Alarm)] public bool PLC1_F069 { get => Get<bool>(); set => Set(value); } // B(涂)左板面夹持机构马达异常(069)
    [PLCBit(BitType.F, 70, LogType.Alarm)] public bool PLC1_F070 { get => Get<bool>(); set => Set(value); } // C(涂)右板面夹持机构前极限(070)
    [PLCBit(BitType.F, 71, LogType.Alarm)] public bool PLC1_F071 { get => Get<bool>(); set => Set(value); } // C(涂)右板面夹持机构后极限(071)
    [PLCBit(BitType.F, 72, LogType.Alarm)] public bool PLC1_F072 { get => Get<bool>(); set => Set(value); } // B(涂)右板面夹持机构马达异常(072)
    [PLCBit(BitType.F, 73, LogType.Alarm)] public bool PLC1_F073 { get => Get<bool>(); set => Set(value); } // B(涂)板面夹持寻边夹板未达定点(073)X0A8
    [PLCBit(BitType.F, 74, LogType.Alarm)] public bool PLC1_F074 { get => Get<bool>(); set => Set(value); } // B(涂)板面夹持寻边放板未达定点(074)X0A9
    [PLCBit(BitType.F, 75, LogType.Alarm)] public bool PLC1_F075 { get => Get<bool>(); set => Set(value); } // B(涂)拉料寻边机构寻边SENSOR异常(075)X8D,X8C
    [PLCBit(BitType.F, 76, LogType.Alarm)] public bool PLC1_F076 { get => Get<bool>(); set => Set(value); } // B(涂)板面夹板侦测SENSOR异常(076)X0AA,X0AB
    [PLCBit(BitType.F, 77, LogType.Alarm)] public bool PLC1_F077 { get => Get<bool>(); set => Set(value); } // C(涂)进料拍板马达前极限(077)
    [PLCBit(BitType.F, 78, LogType.Alarm)] public bool PLC1_F078 { get => Get<bool>(); set => Set(value); } // C(涂)进料拍板马达后极限(078)
    [PLCBit(BitType.F, 79, LogType.Alarm)] public bool PLC1_F079 { get => Get<bool>(); set => Set(value); } // C(涂)墨重异常(079)
    [PLCBit(BitType.F, 80, LogType.Alarm)] public bool PLC1_F080 { get => Get<bool>(); set => Set(value); } // B(涂)进料翻板座水平未达定点(080)X0B0+X0B1
    [PLCBit(BitType.F, 81, LogType.Alarm)] public bool PLC1_F081 { get => Get<bool>(); set => Set(value); } // B(涂)进料翻板座垂直未达定点(081)X0B2+X0B3
    [PLCBit(BitType.F, 82, LogType.Alarm)] public bool PLC1_F082 { get => Get<bool>(); set => Set(value); } // B(涂)进料翻板夹爪夹板未达定点(082)X0B6
    [PLCBit(BitType.F, 83, LogType.Alarm)] public bool PLC1_F083 { get => Get<bool>(); set => Set(value); } // B(涂)进料翻板夹爪放板未达定点(083)X0B7
    [PLCBit(BitType.F, 84, LogType.Alarm)] public bool PLC1_F084 { get => Get<bool>(); set => Set(value); } // B(涂)进料翻板夹座上升未达定点(084)X0B4
    [PLCBit(BitType.F, 85, LogType.Alarm)] public bool PLC1_F085 { get => Get<bool>(); set => Set(value); } // B(涂)进料翻板夹座下降未达定点(085)X0B5
    [PLCBit(BitType.F, 86, LogType.Alarm)] public bool PLC1_F086 { get => Get<bool>(); set => Set(value); } // B(涂)入料横移夹爪伸出未达定点(086)X0C2
    [PLCBit(BitType.F, 87, LogType.Alarm)] public bool PLC1_F087 { get => Get<bool>(); set => Set(value); } // B(涂)入料横移夹爪缩回未达定点(087)X0C3
    [PLCBit(BitType.F, 88, LogType.Alarm)] public bool PLC1_F088 { get => Get<bool>(); set => Set(value); } // B(涂)入料横移伺服马达异常(088)
    [PLCBit(BitType.F, 89, LogType.Alarm)] public bool PLC1_F089 { get => Get<bool>(); set => Set(value); } // B(涂)入料升降伺服马达异常(089)
    [PLCBit(BitType.F, 90, LogType.Alarm)] public bool PLC1_F090 { get => Get<bool>(); set => Set(value); } // B(涂)入料横移夹爪夹板未达定点(090)X0C0
    [PLCBit(BitType.F, 91, LogType.Alarm)] public bool PLC1_F091 { get => Get<bool>(); set => Set(value); } // B(涂)入料横移夹爪放板未达定点(091)X0C1
    [PLCBit(BitType.F, 92, LogType.Alarm)] public bool PLC1_F092 { get => Get<bool>(); set => Set(value); } // B(涂)后秤重夹爪开爪未达定点(092)X0CA
    [PLCBit(BitType.F, 93, LogType.Alarm)] public bool PLC1_F093 { get => Get<bool>(); set => Set(value); } // B(涂)后秤重夹爪夹持未达定点(093)X0CB
    [PLCBit(BitType.F, 94, LogType.Alarm)] public bool PLC1_F094 { get => Get<bool>(); set => Set(value); } // B(涂)后秤重夹爪上升未达定点(094)X0C8
    [PLCBit(BitType.F, 95, LogType.Alarm)] public bool PLC1_F095 { get => Get<bool>(); set => Set(value); } // B(涂)后秤重夹爪下降未达定点(095)X0C9
    [PLCBit(BitType.F, 96, LogType.Alarm)] public bool PLC1_F096 { get => Get<bool>(); set => Set(value); } // B(涂)后秤重升降导轨夹未达定点(096)X0CC
    [PLCBit(BitType.F, 97, LogType.Alarm)] public bool PLC1_F097 { get => Get<bool>(); set => Set(value); } // B(涂)后秤重升降导轨放未达定点(097)X0CD
    [PLCBit(BitType.F, 98, LogType.Alarm)] public bool PLC1_F098 { get => Get<bool>(); set => Set(value); } // C(涂)入料横移伺服马达前极限(098)
    [PLCBit(BitType.F, 99, LogType.Alarm)] public bool PLC1_F099 { get => Get<bool>(); set => Set(value); } // C(涂)入料横移伺服马达后极限(099)
    [PLCBit(BitType.F, 100, LogType.Alarm)] public bool PLC1_F100 { get => Get<bool>(); set => Set(value); } // C(涂)入料升降伺服马达上极限(100)
    [PLCBit(BitType.F, 101, LogType.Alarm)] public bool PLC1_F101 { get => Get<bool>(); set => Set(value); } // C(涂)入料升降伺服马达下极限(101)
    [PLCBit(BitType.F, 102, LogType.Alarm)] public bool PLC1_F102 { get => Get<bool>(); set => Set(value); } // B(涂)入料横移夹爪夹板异常(102)X0C4,X0C5
    [PLCBit(BitType.F, 103, LogType.Alarm)] public bool PLC1_F103 { get => Get<bool>(); set => Set(value); } // B(涂)进料翻转夹板侦测异常(103)X0BA,X0BB
    [PLCBit(BitType.F, 104, LogType.Alarm)] public bool PLC1_F104 { get => Get<bool>(); set => Set(value); } // C(涂)安全门4未关(104)X87
    [PLCBit(BitType.F, 105, LogType.Alarm)] public bool PLC1_F105 { get => Get<bool>(); set => Set(value); } // B(涂)转接旋臂夹爪夹板未达定点(105)X0D1
    [PLCBit(BitType.F, 106, LogType.Alarm)] public bool PLC1_F106 { get => Get<bool>(); set => Set(value); } // B(涂)转接旋臂夹爪放板未达定点(106)X0D0
    [PLCBit(BitType.F, 107, LogType.Alarm)] public bool PLC1_F107 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹边夹爪夹板异常(107)X8C,X8D
    [PLCBit(BitType.F, 108, LogType.Alarm)] public bool PLC1_F108 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.F, 109, LogType.Alarm)] public bool PLC1_F109 { get => Get<bool>(); set => Set(value); } // B(涂)转接旋臂左夹爪夹板异常(109)X0D2
    [PLCBit(BitType.F, 110, LogType.Alarm)] public bool PLC1_F110 { get => Get<bool>(); set => Set(value); } // B(涂)转接旋臂右夹爪夹板异常(110)X0D3
    [PLCBit(BitType.F, 111, LogType.Alarm)] public bool PLC1_F111 { get => Get<bool>(); set => Set(value); } // B(涂)转接旋臂旋转未达定点(111)X6D,X6E,X6F
    [PLCBit(BitType.F, 112, LogType.Alarm)] public bool PLC1_F112 { get => Get<bool>(); set => Set(value); } // B(涂)转接横移伺服马达异常(112)
    [PLCBit(BitType.F, 113, LogType.Alarm)] public bool PLC1_F113 { get => Get<bool>(); set => Set(value); } // B(涂)转接升降伺服马达异常(113)
    [PLCBit(BitType.F, 114, LogType.Alarm)] public bool PLC1_F114 { get => Get<bool>(); set => Set(value); } // C(涂)转接横移伺服马达前极限(114)
    [PLCBit(BitType.F, 115, LogType.Alarm)] public bool PLC1_F115 { get => Get<bool>(); set => Set(value); } // C(涂)转接横移伺服马达后极限(115)
    [PLCBit(BitType.F, 116, LogType.Alarm)] public bool PLC1_F116 { get => Get<bool>(); set => Set(value); } // C(涂)转接升降伺服马达上极限(116)
    [PLCBit(BitType.F, 117, LogType.Alarm)] public bool PLC1_F117 { get => Get<bool>(); set => Set(value); } // C(涂)转接升降伺服马达下极限(117)
    [PLCBit(BitType.F, 118, LogType.Alarm)] public bool PLC1_F118 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹边夹爪外移未达定点(118)X0D4,X0D5
    [PLCBit(BitType.F, 119, LogType.Alarm)] public bool PLC1_F119 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹边夹爪缩回未达定点(119)X0D6,X0D7
    [PLCBit(BitType.F, 120, LogType.Alarm)] public bool PLC1_F120 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹边夹爪上升未达定点(120)X0D8+X0D9
    [PLCBit(BitType.F, 121, LogType.Alarm)] public bool PLC1_F121 { get => Get<bool>(); set => Set(value); } // B(涂)拉料夹边夹爪下降未达定点(121)X0DA+X0DB
    [PLCBit(BitType.F, 122, LogType.Alarm)] public bool PLC1_F122 { get => Get<bool>(); set => Set(value); } // C(涂)滚轮使用已达设定片数(122)
    [PLCBit(BitType.F, 123, LogType.Alarm)] public bool PLC1_F123 { get => Get<bool>(); set => Set(value); } // A(涂)进炉掉板异常(123)X0D2+X0D3
    [PLCBit(BitType.F, 124, LogType.Alarm)] public bool PLC1_F124 { get => Get<bool>(); set => Set(value); } // C(涂)滚轮未校正，请校正(124)
    [PLCBit(BitType.F, 125, LogType.Alarm)] public bool PLC1_F125 { get => Get<bool>(); set => Set(value); } // B(涂)前秤重夹爪异常(125)
    [PLCBit(BitType.F, 126, LogType.Alarm)] public bool PLC1_F126 { get => Get<bool>(); set => Set(value); } // B(涂)后秤重夹爪异常(126)
    [PLCBit(BitType.F, 127, LogType.Alarm)] public bool PLC1_F127 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.F, 128, LogType.Alarm)] public bool PLC1_F128 { get => Get<bool>(); set => Set(value); } // B(涂)滚轮校正异常(128)
    [PLCBit(BitType.F, 129, LogType.Alarm)] public bool PLC1_F129 { get => Get<bool>(); set => Set(value); } // B(涂)下寻边寻边异常(129)
    [PLCBit(BitType.F, 130, LogType.Alarm)] public bool PLC1_F130 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.F, 131, LogType.Alarm)] public bool PLC1_F131 { get => Get<bool>(); set => Set(value); } // C(涂)塞孔刮刀使用片数到达(131)
    [PLCBit(BitType.F, 132, LogType.Alarm)] public bool PLC1_F132 { get => Get<bool>(); set => Set(value); } // C(涂)D.BAR使用时数到达(132)
    [PLCBit(BitType.F, 133, LogType.Alarm)] public bool PLC1_F133 { get => Get<bool>(); set => Set(value); } // C(涂)侧刮刀使用时数到达(133)
    [PLCBit(BitType.F, 134, LogType.Alarm)] public bool PLC1_F134 { get => Get<bool>(); set => Set(value); } // C_PC断线中(134)
    [PLCBit(BitType.F, 135, LogType.Alarm)] public bool PLC1_F135 { get => Get<bool>(); set => Set(value); } // B(涂)下料升降伺服马达异常(135)
    [PLCBit(BitType.F, 136, LogType.Alarm)] public bool PLC1_F136 { get => Get<bool>(); set => Set(value); } // C(涂)下料升降伺服马达上极限(136)
    [PLCBit(BitType.F, 137, LogType.Alarm)] public bool PLC1_F137 { get => Get<bool>(); set => Set(value); } // C(涂)下料升降伺服马达下极限(137)
    [PLCBit(BitType.F, 138, LogType.Alarm)] public bool PLC1_F138 { get => Get<bool>(); set => Set(value); } // B(涂)下料横移伺服马达异常(138)
    [PLCBit(BitType.F, 139, LogType.Alarm)] public bool PLC1_F139 { get => Get<bool>(); set => Set(value); } // C(涂)下料横移伺服马达前极限(139)
    [PLCBit(BitType.F, 140, LogType.Alarm)] public bool PLC1_F140 { get => Get<bool>(); set => Set(value); } // C(涂)下料横移伺服马达后极限(140)
    [PLCBit(BitType.F, 141, LogType.Alarm)] public bool PLC1_F141 { get => Get<bool>(); set => Set(value); } // C(涂)前D BAR油墨低液位警报(141)X8E
    [PLCBit(BitType.F, 142, LogType.Alarm)] public bool PLC1_F142 { get => Get<bool>(); set => Set(value); } // C(涂)后D BAR油墨低液位警报(142)X8F
    [PLCBit(BitType.F, 143, LogType.Alarm)] public bool PLC1_F143 { get => Get<bool>(); set => Set(value); } // (空) 原表無對應，保留索引

    // ==================== M 點位 ====================
    [PLCBit(BitType.M, 66, LogType.Alarm)] public bool PLC1_M0066 { get => Get<bool>(); set => Set(value); } // C_维修保养中
    [PLCBit(BitType.M, 67, LogType.Alarm)] public bool PLC1_M0067 { get => Get<bool>(); set => Set(value); } // C_後方板架记忆有料无法步进一行程(67)
    [PLCBit(BitType.M, 68, LogType.Alarm)] public bool PLC1_M0068 { get => Get<bool>(); set => Set(value); } // C_出料板架有料记忆手动清除
    [PLCBit(BitType.M, 3671, LogType.Alarm)] public bool PLC1_M3671 { get => Get<bool>(); set => Set(value); } // C_涂布轮校正完成
    [PLCBit(BitType.M, 211, LogType.Alarm)] public bool PLC1_M0211 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 203, LogType.Alarm)] public bool PLC1_M0203 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 231, LogType.Alarm)] public bool PLC1_M0231 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 230, LogType.Alarm)] public bool PLC1_M0230 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 231, LogType.Alarm)] public bool PLC1_M0231_2 { get => Get<bool>(); set => Set(value); } // (空) 避免重複名稱，加後綴
    [PLCBit(BitType.M, 232, LogType.Alarm)] public bool PLC1_M0232 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 621, LogType.Alarm)] public bool PLC1_M0621 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 622, LogType.Alarm)] public bool PLC1_M0622 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2500, LogType.Alarm)] public bool PLC1_M2500 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2501, LogType.Alarm)] public bool PLC1_M2501 { get => Get<bool>(); set => Set(value); } // B(夹)主传动INV.3异常(601)X20D
    [PLCBit(BitType.M, 2502, LogType.Alarm)] public bool PLC1_M2502 { get => Get<bool>(); set => Set(value); } // B(夹)主传动步进异常(602)
    [PLCBit(BitType.M, 2503, LogType.Alarm)] public bool PLC1_M2503 { get => Get<bool>(); set => Set(value); } // B(夹)上传动逾时未运转(603)
    [PLCBit(BitType.M, 2504, LogType.Alarm)] public bool PLC1_M2504 { get => Get<bool>(); set => Set(value); } // A(夹)上传动卡板异常(604)X207
    [PLCBit(BitType.M, 2505, LogType.Alarm)] public bool PLC1_M2505 { get => Get<bool>(); set => Set(value); } // B(夹)上传动强制运转模式(605)
    [PLCBit(BitType.M, 2506, LogType.Alarm)] public bool PLC1_M2506 { get => Get<bool>(); set => Set(value); } // B(夹)进料动作逾时(606)
    [PLCBit(BitType.M, 2507, LogType.Alarm)] public bool PLC1_M2507 { get => Get<bool>(); set => Set(value); } // B(夹)进料机构开爪定点异常(607)X202+X280
    [PLCBit(BitType.M, 2508, LogType.Alarm)] public bool PLC1_M2508 { get => Get<bool>(); set => Set(value); } // B(夹)进料机构夹持定点异常(608)X203+X281
    [PLCBit(BitType.M, 2509, LogType.Alarm)] public bool PLC1_M2509 { get => Get<bool>(); set => Set(value); } // B(夹)出料机构开爪定点异常(609)X205+X282
    [PLCBit(BitType.M, 2510, LogType.Alarm)] public bool PLC1_M2510 { get => Get<bool>(); set => Set(value); } // B(夹)出料机构夹持定点异常(610)X206+X283
    [PLCBit(BitType.M, 2511, LogType.Alarm)] public bool PLC1_M2511 { get => Get<bool>(); set => Set(value); } // B(夹)自动给油油位不足(611)X209
    [PLCBit(BitType.M, 2512, LogType.Alarm)] public bool PLC1_M2512 { get => Get<bool>(); set => Set(value); } // B(夹)自动给油帮浦过载异常(612)X20E
    [PLCBit(BitType.M, 2513, LogType.Alarm)] public bool PLC1_M2513 { get => Get<bool>(); set => Set(value); } // C(夹)未达原点无法启动(613)
    [PLCBit(BitType.M, 2514, LogType.Alarm)] public bool PLC1_M2514 { get => Get<bool>(); set => Set(value); } // A(夹)张力气缸压力异常(614)X204
    [PLCBit(BitType.M, 2515, LogType.Alarm)] public bool PLC1_M2515 { get => Get<bool>(); set => Set(value); } // A(夹)主进气压力异常(615)X208
    [PLCBit(BitType.M, 2516, LogType.Alarm)] public bool PLC1_M2516 { get => Get<bool>(); set => Set(value); } // C(夹)急停复归要求(616)
    [PLCBit(BitType.M, 2517, LogType.Alarm)] public bool PLC1_M2517 { get => Get<bool>(); set => Set(value); } // C(夹)紧急停止1开关压下(617)X210
    [PLCBit(BitType.M, 2518, LogType.Alarm)] public bool PLC1_M2518 { get => Get<bool>(); set => Set(value); } // C(夹)安全门1未关(618)X224
    [PLCBit(BitType.M, 2519, LogType.Alarm)] public bool PLC1_M2519 { get => Get<bool>(); set => Set(value); } // C(夹)安全门2未关(619)X225
    [PLCBit(BitType.M, 2520, LogType.Alarm)] public bool PLC1_M2520 { get => Get<bool>(); set => Set(value); } // B(夹)第1-1加热风车过载(620)X218
    [PLCBit(BitType.M, 2521, LogType.Alarm)] public bool PLC1_M2521 { get => Get<bool>(); set => Set(value); } // B(夹)第1段低温警报(621)
    [PLCBit(BitType.M, 2522, LogType.Alarm)] public bool PLC1_M2522 { get => Get<bool>(); set => Set(value); } // B(夹)第1段温控器超温(622)X21B
    [PLCBit(BitType.M, 2523, LogType.Alarm)] public bool PLC1_M2523 { get => Get<bool>(); set => Set(value); } // B(夹)第1-1 OTP超温(623)X21C
    [PLCBit(BitType.M, 2524, LogType.Alarm)] public bool PLC1_M2524 { get => Get<bool>(); set => Set(value); } // B(夹)第2-1加热风车过载(624)X228
    [PLCBit(BitType.M, 2525, LogType.Alarm)] public bool PLC1_M2525 { get => Get<bool>(); set => Set(value); } // B(夹)第2段低温警报(625)
    [PLCBit(BitType.M, 2526, LogType.Alarm)] public bool PLC1_M2526 { get => Get<bool>(); set => Set(value); } // B(夹)第2段温控器超温(626)X22B
    [PLCBit(BitType.M, 2527, LogType.Alarm)] public bool PLC1_M2527 { get => Get<bool>(); set => Set(value); } // B(夹)第2-1 OTP超温(627)X22C
    [PLCBit(BitType.M, 2528, LogType.Alarm)] public bool PLC1_M2528 { get => Get<bool>(); set => Set(value); } // B(夹)第1段循环风车INV.1异常(628)X219
    [PLCBit(BitType.M, 2529, LogType.Alarm)] public bool PLC1_M2529 { get => Get<bool>(); set => Set(value); } // B(夹)第2段循环风车INV.2异常(629)X229
    [PLCBit(BitType.M, 2530, LogType.Alarm)] public bool PLC1_M2530 { get => Get<bool>(); set => Set(value); } // B(夹)第(1)段加热NFB跳脱检知(630)X21D
    [PLCBit(BitType.M, 2531, LogType.Alarm)] public bool PLC1_M2531 { get => Get<bool>(); set => Set(value); } // B(夹)第(2)段加热NFB跳脱检知(631)X22D
    [PLCBit(BitType.M, 2532, LogType.Alarm)] public bool PLC1_M2532 { get => Get<bool>(); set => Set(value); } // B(夹)集尘风车过载(632)X215
    [PLCBit(BitType.M, 2533, LogType.Alarm)] public bool PLC1_M2533 { get => Get<bool>(); set => Set(value); } // B(夹)出料旋臂旋转马达INV.4异常(633)
    [PLCBit(BitType.M, 2534, LogType.Alarm)] public bool PLC1_M2534 { get => Get<bool>(); set => Set(value); } // B(夹)出料旋臂上升未达定点(634)
    [PLCBit(BitType.M, 2535, LogType.Alarm)] public bool PLC1_M2535 { get => Get<bool>(); set => Set(value); } // B(夹)出料旋臂下降未达定点(635)
    [PLCBit(BitType.M, 2536, LogType.Alarm)] public bool PLC1_M2536 { get => Get<bool>(); set => Set(value); } // B(夹)出料旋臂伸出未达定点(636)
    [PLCBit(BitType.M, 2537, LogType.Alarm)] public bool PLC1_M2537 { get => Get<bool>(); set => Set(value); } // B(夹)出料旋臂缩回未达定点(637)
    [PLCBit(BitType.M, 2538, LogType.Alarm)] public bool PLC1_M2538 { get => Get<bool>(); set => Set(value); } // B(夹)出料旋臂夹爪夹板未达定点(638)X23B
    [PLCBit(BitType.M, 2539, LogType.Alarm)] public bool PLC1_M2539 { get => Get<bool>(); set => Set(value); } // B(夹)出料旋臂夹爪放板未达定点(639)X23A
    [PLCBit(BitType.M, 2540, LogType.Alarm)] public bool PLC1_M2540 { get => Get<bool>(); set => Set(value); } // B(夹)出料旋臂左夹爪夹板异常(640)X23E
    [PLCBit(BitType.M, 2541, LogType.Alarm)] public bool PLC1_M2541 { get => Get<bool>(); set => Set(value); } // B(夹)出料旋臂右夹爪夹板异常(641)X23F
    [PLCBit(BitType.M, 2542, LogType.Alarm)] public bool PLC1_M2542 { get => Get<bool>(); set => Set(value); } // B(夹)进料开爪压板伸未达定点(642)X284+X286
    [PLCBit(BitType.M, 2543, LogType.Alarm)] public bool PLC1_M2543 { get => Get<bool>(); set => Set(value); } // B(夹)进料开爪压板缩未达定点(643)X285+X287
    [PLCBit(BitType.M, 2544, LogType.Alarm)] public bool PLC1_M2544 { get => Get<bool>(); set => Set(value); } // B(夹)出料开爪压板伸未达定点(644)X288+X28A
    [PLCBit(BitType.M, 2545, LogType.Alarm)] public bool PLC1_M2545 { get => Get<bool>(); set => Set(value); } // B(夹)出料开爪压板缩未达定点(645)X289+X28B
    [PLCBit(BitType.M, 2546, LogType.Alarm)] public bool PLC1_M2546 { get => Get<bool>(); set => Set(value); } // B(夹)电源相序异常(646)X216
    [PLCBit(BitType.M, 2547, LogType.Alarm)] public bool PLC1_M2547 { get => Get<bool>(); set => Set(value); } // B(夹)<客户端>排风系统未运转(647)X217
    [PLCBit(BitType.M, 2548, LogType.Alarm)] public bool PLC1_M2548 { get => Get<bool>(); set => Set(value); } // C(夹)水平校正负极限(648)
    [PLCBit(BitType.M, 2549, LogType.Alarm)] public bool PLC1_M2549 { get => Get<bool>(); set => Set(value); } // C(夹)水平校正正极限(649)
    [PLCBit(BitType.M, 2550, LogType.Alarm)] public bool PLC1_M2550 { get => Get<bool>(); set => Set(value); } // B(夹)水平校正夹板未达定点(650)X230
    [PLCBit(BitType.M, 2551, LogType.Alarm)] public bool PLC1_M2551 { get => Get<bool>(); set => Set(value); } // B(夹)水平校正放板未达定点(651)X231
    [PLCBit(BitType.M, 2552, LogType.Alarm)] public bool PLC1_M2552 { get => Get<bool>(); set => Set(value); } // B(夹)水平校正马达异常(652)
    [PLCBit(BitType.M, 2553, LogType.Alarm)] public bool PLC1_M2553 { get => Get<bool>(); set => Set(value); } // B(夹)水平校正夹爪夹板异常(653)
    [PLCBit(BitType.M, 2554, LogType.Alarm)] public bool PLC1_M2554 { get => Get<bool>(); set => Set(value); } // C(夹)紧急停止2开关压下(654)X211
    [PLCBit(BitType.M, 2555, LogType.Alarm)] public bool PLC1_M2555 { get => Get<bool>(); set => Set(value); } // C(夹)安全门复归要求(655)X224
    [PLCBit(BitType.M, 2556, LogType.Alarm)] public bool PLC1_M2556 { get => Get<bool>(); set => Set(value); } // B(夹)进料夹爪异常(656)X202,X280
    [PLCBit(BitType.M, 2557, LogType.Alarm)] public bool PLC1_M2557 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2558, LogType.Alarm)] public bool PLC1_M2558 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2559, LogType.Alarm)] public bool PLC1_M2559 { get => Get<bool>(); set => Set(value); } // B(夹)水平校正SENSOR异常(659)X233,X232
    [PLCBit(BitType.M, 2560, LogType.Alarm)] public bool PLC1_M2560 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2561, LogType.Alarm)] public bool PLC1_M2561 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2562, LogType.Alarm)] public bool PLC1_M2562 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2563, LogType.Alarm)] public bool PLC1_M2563 { get => Get<bool>(); set => Set(value); } // A(夹)炉内掉板异常(663)X20F
    [PLCBit(BitType.M, 2564, LogType.Alarm)] public bool PLC1_M2564 { get => Get<bool>(); set => Set(value); } // C(夹)出料确认无板(664)X20A
    [PLCBit(BitType.M, 2565, LogType.Alarm)] public bool PLC1_M2565 { get => Get<bool>(); set => Set(value); } // B(夹)下料横移SENSOR异常(665)
    [PLCBit(BitType.M, 2566, LogType.Alarm)] public bool PLC1_M2566 { get => Get<bool>(); set => Set(value); } // B(夹)进料开爪逾时未关爪异常(666)
    [PLCBit(BitType.M, 2567, LogType.Alarm)] public bool PLC1_M2567 { get => Get<bool>(); set => Set(value); } // B(夹)出料开爪逾时未关爪异常(667)
    [PLCBit(BitType.M, 2568, LogType.Alarm)] public bool PLC1_M2568 { get => Get<bool>(); set => Set(value); } // B(夹)上传动出料有板无法出板提示(668)
    [PLCBit(BitType.M, 2569, LogType.Alarm)] public bool PLC1_M2569 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2570, LogType.Alarm)] public bool PLC1_M2570 { get => Get<bool>(); set => Set(value); } // B(夹)第3段加热风车过载(670)
    [PLCBit(BitType.M, 2571, LogType.Alarm)] public bool PLC1_M2571 { get => Get<bool>(); set => Set(value); } // B(夹)第3段低温警报(671)
    [PLCBit(BitType.M, 2572, LogType.Alarm)] public bool PLC1_M2572 { get => Get<bool>(); set => Set(value); } // B(夹)第3段温控器超温(672)
    [PLCBit(BitType.M, 2573, LogType.Alarm)] public bool PLC1_M2573 { get => Get<bool>(); set => Set(value); } // B(夹)第3段OTP超温(673)
    [PLCBit(BitType.M, 2574, LogType.Alarm)] public bool PLC1_M2574 { get => Get<bool>(); set => Set(value); } // B(夹)第3段循环风车INV.1异常(674)
    [PLCBit(BitType.M, 2575, LogType.Alarm)] public bool PLC1_M2575 { get => Get<bool>(); set => Set(value); } // B(夹)第(3)段加热NFB跳脱检知(675)
    [PLCBit(BitType.M, 2576, LogType.Alarm)] public bool PLC1_M2576 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2577, LogType.Alarm)] public bool PLC1_M2577 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2578, LogType.Alarm)] public bool PLC1_M2578 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2579, LogType.Alarm)] public bool PLC1_M2579 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2580, LogType.Alarm)] public bool PLC1_M2580 { get => Get<bool>(); set => Set(value); } // B(夹)第1-2 OTP超温(660)X21E
    [PLCBit(BitType.M, 2581, LogType.Alarm)] public bool PLC1_M2581 { get => Get<bool>(); set => Set(value); } // B(夹)第2-2 OTP超温(661)X22E
    [PLCBit(BitType.M, 2582, LogType.Alarm)] public bool PLC1_M2582 { get => Get<bool>(); set => Set(value); } // B(夹)第1-2段加热风车过载(676)X21D
    [PLCBit(BitType.M, 2583, LogType.Alarm)] public bool PLC1_M2583 { get => Get<bool>(); set => Set(value); } // B(夹)第2-2段加热风车过载(677)X22D
    [PLCBit(BitType.M, 2584, LogType.Alarm)] public bool PLC1_M2584 { get => Get<bool>(); set => Set(value); } // B(夹)第1槽压差异常
    [PLCBit(BitType.M, 2585, LogType.Alarm)] public bool PLC1_M2585 { get => Get<bool>(); set => Set(value); } // B(夹)第2槽压差异常
    [PLCBit(BitType.M, 2586, LogType.Alarm)] public bool PLC1_M2586 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2587, LogType.Alarm)] public bool PLC1_M2587 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2588, LogType.Alarm)] public bool PLC1_M2588 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2589, LogType.Alarm)] public bool PLC1_M2589 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2590, LogType.Alarm)] public bool PLC1_M2590 { get => Get<bool>(); set => Set(value); } // B(夹)进料钩爪压板钩未达定点(690)
    [PLCBit(BitType.M, 2591, LogType.Alarm)] public bool PLC1_M2591 { get => Get<bool>(); set => Set(value); } // B(夹)进料钩爪压板放未达定点(691)
    [PLCBit(BitType.M, 2592, LogType.Alarm)] public bool PLC1_M2592 { get => Get<bool>(); set => Set(value); } // B(夹)出料钩爪压板钩未达定点(692)
    [PLCBit(BitType.M, 2593, LogType.Alarm)] public bool PLC1_M2593 { get => Get<bool>(); set => Set(value); } // B(夹)出料钩爪压板放未达定点(693)
    [PLCBit(BitType.M, 2594, LogType.Alarm)] public bool PLC1_M2594 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2595, LogType.Alarm)] public bool PLC1_M2595 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2596, LogType.Alarm)] public bool PLC1_M2596 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2597, LogType.Alarm)] public bool PLC1_M2597 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2598, LogType.Alarm)] public bool PLC1_M2598 { get => Get<bool>(); set => Set(value); } // (空)
    [PLCBit(BitType.M, 2599, LogType.Alarm)] public bool PLC1_M2599 { get => Get<bool>(); set => Set(value); } // (空)


    public Coater1DataModel(IGate plcGate,
                           int plcIndex,
                           string plcTag,
                           (Dictionary<BitType, int> bits_shift, Dictionary<DataType, int> datas_shift) shift =
                               new()) : base(plcGate, plcIndex, plcTag, shift)
    {
    }
}