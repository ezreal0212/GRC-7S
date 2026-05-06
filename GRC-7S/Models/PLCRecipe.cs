using System.Text.Json.Serialization;
using GPMVVM.Models;
using MongoDB.Bson.Serialization.Attributes;

namespace GRC7S.Models;

/// <summary>PLC配方</summary>
[OrderedObject]
[BsonIgnoreExtraElements]
public class PLCRecipe : RecipeBase<PLCRecipe>
{

    public double InkWeightToleranceMin => 0.1;
    public double InkWeightToleranceMax => 2.0;


    public double FeedingDownSpeedMin => 5.00;
    public double FeedingDownSpeedMax => 20.00;

    public double CoatingSpeedMin => 0.5;
    public double CoatingSpeedMax => 5.5;

    public short PlugTimesMin => 0;
    public short PlugTimesMax => 99;

    public short CoatingTimesMin => 1;
    public short CoatingTimesMax => 99;

    public double DBarMin => 0.80;
    public double DBarMax => 3.00;

    public short WidthMin => 480;
    public short WidthMax => 530;


    public  double BakingTimeMin     => 5.0;
    public  double BakingTimeMax     => 99.0;
    public double OvenTempMin => 40.0;
    public double OvenTempMax => 160.0;


    public double InkWeightMin => 1.0;
    public double InkWeightMax => 99.9;

    public  short On                 => 1;
    public  short Off                => 0;
   
    public const int Digits0         = 0;
    public const int Digits1         = 1;

    [JsonIgnore]
    [OrderIndex(0)]
    [LanguageTranslator("Updated Time", "更新時間", "更新时间")]
    public override DateTime Updated { get; set; }

    [JsonIgnore]
    [OrderIndex(1)]
    [LanguageTranslator("Editor", "修改者", "修改者")]
    public override string Editor { get; set; } = string.Empty;

    [JsonIgnore]
    [OrderIndex(2)]
    [LanguageTranslator("Editor Level", "權限", "权限")]
    public override UserLevel EditorLevel { get; set; }

    [JsonIgnore]
    [OrderIndex(26)]
    /// <summary> 料號設定 </summary>
    public string PartNumberNameSV
    {
        get => Get<string>();
        set => Set(value);
    }

    [JsonIgnore]
    [OrderIndex(26)]
    /// <summary> 油墨型號設定 </summary>
    public string InkNameSV
    {
        get => Get<string>();
        set => Set(value);
    }

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 版寬設定 </summary>
    public short SubstrateWidthSV
    {
        get => Get<short>();
        set => Set(Clamp((value), WidthMin, WidthMax));
    }


    #region Coater1



    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 塗佈速度 </summary>
    public double Coater1CoatingSpeed
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), CoatingSpeedMin, CoatingSpeedMax));
    }

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 墨重誤差 </summary>
    public double Coater1InkWeightTolerance
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), InkWeightToleranceMin, InkWeightToleranceMax));
    }

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 入料下降速度 </summary>
    public double Coater1FeedingDownSpeed
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), FeedingDownSpeedMin, FeedingDownSpeedMax));
    }


    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 塞孔次數 </summary>
    public short Coater1PlugTimes
    {
        get => Get<short>();
        set => Set(Clamp((value), PlugTimesMin, PlugTimesMax));
    }

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 塗佈次數 </summary>
    public short Coater1CoatingTimes
    {
        get => Get<short>();
        set => Set(Clamp((value), CoatingTimesMin, CoatingTimesMax));
    }


    [JsonIgnore]
    [OrderIndex(4)]
    /// <summary> 烘烤時間設定 (Min) </summary>
    public double Coater1BakingTimeSV
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), BakingTimeMin, BakingTimeMax));
    }

    [JsonIgnore]
    [OrderIndex(5)]
    /// <summary> 刮刀壓力1 </summary>
    public double Coater1BladePressure1SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(6)]
    /// <summary> 刮刀壓力2 </summary>
    public double Coater1BladePressure2SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(7)]
    /// <summary> 刮刀壓力4 </summary>
    public double Coater1BladePressure3SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(8)]
    /// <summary> 刮刀壓力4 </summary>
    public double Coater1BladePressure4SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }


    [JsonIgnore]
    [OrderIndex(9)]
    /// <summary> 第1段溫度設定 (℃) </summary>
    public double Coater1OvenSV1
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }

    [JsonIgnore]
    [OrderIndex(10)]
    /// <summary> 第2段溫度設定 (℃) </summary>
    public double Coater1OvenSV2
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }

    #endregion

    #region Coater2

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 塗佈速度 </summary>
    public double Coater2CoatingSpeed
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), CoatingSpeedMin, CoatingSpeedMax));
    }

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 墨重誤差 </summary>
    public double Coater2InkWeightTolerance
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), InkWeightToleranceMin, InkWeightToleranceMax));
    }

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 入料下降速度 </summary>
    public double Coater2FeedingDownSpeed
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), FeedingDownSpeedMin, FeedingDownSpeedMax));
    }

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 塗佈次數 </summary>
    public short Coater2CoatingTimes
    {
        get => Get<short>();
        set => Set(Clamp((value), CoatingTimesMin, CoatingTimesMax));
    }

    [JsonIgnore]
    [OrderIndex(12)]
    /// <summary> 烘烤時間設定 (Min) </summary>
    public double Coater2BakingTimeSV
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), BakingTimeMin, BakingTimeMax));
    }

    [JsonIgnore]
    [OrderIndex(13)]
    /// <summary> 刮刀壓力1 </summary>
    public double Coater2BladePressure1SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(14)]
    /// <summary> 刮刀壓力2 </summary>
    public double Coater2BladePressure2SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(15)]
    /// <summary> 刮刀壓力4 </summary>
    public double Coater2BladePressure3SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(16)]
    /// <summary> 刮刀壓力4 </summary>
    public double Coater2BladePressure4SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(17)]
    /// <summary> 第1段溫度設定 (℃) </summary>
    public double Coater2OvenSV1
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }

    [JsonIgnore]
    [OrderIndex(18)]
    /// <summary> 第2段溫度設定 (℃) </summary>
    public double Coater2OvenSV2
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }


    #endregion

    #region Coater3

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 塗佈速度 </summary>
    public double Coater3CoatingSpeed
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), CoatingSpeedMin, CoatingSpeedMax));
    }


    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 墨重誤差 </summary>
    public double Coater3InkWeightTolerance
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), InkWeightToleranceMin, InkWeightToleranceMax));
    }

    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 入料下降速度 </summary>
    public double Coater3FeedingDownSpeed
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), FeedingDownSpeedMin, FeedingDownSpeedMax));
    }


    [JsonIgnore]
    [OrderIndex(22)]
    /// <summary> 塗佈次數 </summary>
    public short Coater3CoatingTimes
    {
        get => Get<short>();
        set => Set(Clamp((value), CoatingTimesMin, CoatingTimesMax));
    }

    [JsonIgnore]
    [OrderIndex(12)]
    /// <summary> 烘烤時間設定 (Min) </summary>
    public double Coater3BakingTimeSV
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), BakingTimeMin, BakingTimeMax));
    }

    [JsonIgnore]
    [OrderIndex(13)]
    /// <summary> 刮刀壓力1 </summary>
    public double Coater3BladePressure1SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(14)]
    /// <summary> 刮刀壓力2 </summary>
    public double Coater3BladePressure2SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(15)]
    /// <summary> 刮刀壓力4 </summary>
    public double Coater3BladePressure3SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(16)]
    /// <summary> 刮刀壓力4 </summary>
    public double Coater3BladePressure4SV
    {
        get => Get<double>();
        set => Set(Clamp(Round2(value), DBarMin, DBarMax));
    }

    [JsonIgnore]
    [OrderIndex(17)]
    /// <summary> 第1段溫度設定 (℃) </summary>
    public double Coater3OvenSV1
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }

    [JsonIgnore]
    [OrderIndex(18)]
    /// <summary> 第2段溫度設定 (℃) </summary>
    public double Coater3OvenSV2
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }

    [JsonIgnore]
    [OrderIndex(18)]
    /// <summary> 第3段溫度設定 (℃) </summary>
    public double Coater3OvenSV3
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }


    [JsonIgnore]
    [OrderIndex(18)]
    /// <summary> 第2段溫度設定 (℃) </summary>
    public double Coater3OvenSV4
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }


    [JsonIgnore]
    [OrderIndex(18)]
    /// <summary> 第5段溫度設定 (℃) </summary>
    public double Coater3OvenSV5
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }


    [JsonIgnore]
    [OrderIndex(18)]
    /// <summary> 第6段溫度設定 (℃) </summary>
    public double Coater3OvenSV6
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }


    [JsonIgnore]
    [OrderIndex(18)]
    /// <summary> 第7段溫度設定 (℃) </summary>
    public double Coater3OvenSV7
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }


    [JsonIgnore]
    [OrderIndex(18)]
    /// <summary> 第8段溫度設定 (℃) </summary>
    public double Coater3OvenSV8
    {
        get => Get<double>();
        set => Set(Clamp(Round1(value), OvenTempMin, OvenTempMax));
    }




    #endregion




    private T Clamp<T>(T value, T min, T max) where T : IComparable<T>
    {
        if (value.CompareTo(max) > 0) return max;
        if (value.CompareTo(min) < 0) return min;
        return value;
    }

    private double Round1(double v)
        => Math.Round(v, 1, MidpointRounding.AwayFromZero);

    private double Round2(double v)
       => Math.Round(v, 2, MidpointRounding.AwayFromZero);

    public PLCRecipe(){}

    public PLCRecipe(string name, string user, UserLevel level) : base(name, user, level)
    {

        // Coater1
      
        PartNumberNameSV              = "";
        InkNameSV                     = "";
        SubstrateWidthSV              = 500;

        Coater1CoatingSpeed           = 0.5;
        Coater1CoatingTimes           = 1;
        Coater1PlugTimes              = 1;
        Coater1FeedingDownSpeed       = 5.0;      
        Coater1InkWeightTolerance     = 0.5;

        Coater1BladePressure1SV       = 1.50;
        Coater1BladePressure2SV       = 1.50;
        Coater1BladePressure3SV       = 1.50;
        Coater1BladePressure4SV       = 1.50;

        Coater1BakingTimeSV           = 30.0;
        Coater1OvenSV1                = 120.0;
        Coater1OvenSV2                = 120.0;

        Coater2CoatingSpeed           = 0.5;
        Coater2CoatingTimes           = 1;      
        Coater2FeedingDownSpeed       = 5.0;
        Coater2InkWeightTolerance     = 0.5;

        Coater2BladePressure1SV       = 1.50;
        Coater2BladePressure2SV       = 1.50;
        Coater2BladePressure3SV       = 1.50;
        Coater2BladePressure4SV       = 1.50;
     
        Coater2BakingTimeSV           = 30.0;
        Coater2OvenSV1                = 120.0;
        Coater2OvenSV2                = 120.0;

        Coater3CoatingSpeed           = 0.5;
        Coater3CoatingTimes           = 1;
        Coater3FeedingDownSpeed       = 5.0;
        Coater3InkWeightTolerance     = 0.5;

        Coater3BladePressure1SV       = 1.50;
        Coater3BladePressure2SV       = 1.50;
        Coater3BladePressure3SV       = 1.50;
        Coater3BladePressure4SV       = 1.50;
      
        Coater3BakingTimeSV           = 30.0;
        Coater3OvenSV1                = 120.0;
        Coater3OvenSV2                = 120.0;
        Coater3OvenSV3                = 120.0;
        Coater3OvenSV4                = 120.0;
        Coater3OvenSV5                = 120.0;
        Coater3OvenSV6                = 120.0;
        Coater3OvenSV7                = 120.0;
        Coater3OvenSV8                = 120.0;
    }


    public override bool Equals(PLCRecipe? other) =>
    other                                              != null &&
    //RecipeName                                         == other.RecipeName &&

    //Coater1StepIntervalCountSV == other.Coater1StepIntervalCountSV &&
    //LotNameSV.ToString() == other.LotNameSV.ToString() &&
    //PartNumberNameSV.ToString() == other.PartNumberNameSV.ToString() &&
    //Coater1SubstrateWidthSV.ToString() == other.Coater1SubstrateWidthSV.ToString() &&
    //Coater1InkWeightSV.ToString("0.0") == other.Coater1InkWeightSV.ToString("0.0") &&
    Coater1BakingTimeSV.ToString("0.0") == other.Coater1BakingTimeSV.ToString("0.0") &&
    //Coater1BladePressure1SV.ToString("0.00") == other.Coater1BladePressure1SV.ToString("0.00") &&
    //Coater1BladePressure2SV.ToString("0.00") == other.Coater1BladePressure2SV.ToString("0.00") &&
    //Coater1BladePressure3SV.ToString("0.00") == other.Coater1BladePressure3SV.ToString("0.00") &&
    //Coater1BladePressure4SV.ToString("0.00") == other.Coater1BladePressure4SV.ToString("0.00") &&
    Coater1OvenSV1.ToString("0.0") == other.Coater1OvenSV1.ToString("0.0") &&
    Coater1OvenSV2.ToString("0.0") == other.Coater1OvenSV2.ToString("0.0") &&

    //Coater2InkWeightSV.ToString("0.0") == other.Coater2InkWeightSV.ToString("0.0") &&
    Coater2BakingTimeSV.ToString("0.0") == other.Coater2BakingTimeSV.ToString("0.0") &&
    //Coater2BladePressure1SV.ToString("0.00") == other.Coater2BladePressure1SV.ToString("0.00") &&
    //Coater2BladePressure2SV.ToString("0.00") == other.Coater2BladePressure2SV.ToString("0.00") &&
    //Coater2BladePressure3SV.ToString("0.00") == other.Coater2BladePressure3SV.ToString("0.00") &&
    //Coater2BladePressure4SV.ToString("0.00") == other.Coater2BladePressure4SV.ToString("0.00") &&
    Coater2OvenSV1.ToString("0.0") == other.Coater2OvenSV1.ToString("0.0") &&
    Coater2OvenSV2.ToString("0.0") == other.Coater2OvenSV2.ToString("0.0") ;
    public override PLCRecipe Copy(string user, UserLevel level) => new()
                                                                    {
        //Updated                              = DateTime.Now,
        //RecipeName                           = RecipeName,
        //Editor                               = user,
        //EditorLevel                          = level,
        ////Coater1StepIntervalCountSV = Coater1StepIntervalCountSV,
        //LotNameSV = LotNameSV,
        //PartNumberNameSV = PartNumberNameSV,
        //Coater1SubstrateWidthSV = Coater1SubstrateWidthSV,
        //Coater1InkWeightSV = Coater1InkWeightSV,
        //Coater1BakingTimeSV        = Coater1BakingTimeSV,
        //Coater1BladePressure1SV    = Coater1BladePressure1SV,
        //Coater1BladePressure2SV     = Coater1BladePressure2SV,
        //Coater1BladePressure3SV     = Coater1BladePressure3SV,
        //Coater1BladePressure4SV      = Coater1BladePressure4SV,
        //Coater1OvenSV1             = Coater1OvenSV1,
        //Coater1OvenSV2             = Coater1OvenSV2,

        ////Coater2StepIntervalCountSV   = Coater2StepIntervalCountSV,
        //Coater2InkWeightSV = Coater2InkWeightSV,
        //Coater2BakingTimeSV        = Coater2BakingTimeSV,
        //Coater2BladePressure1SV    = Coater2BladePressure1SV,
        //Coater2BladePressure2SV     = Coater2BladePressure2SV,
        //Coater2BladePressure3SV     = Coater2BladePressure3SV,
        //Coater2BladePressure4SV      = Coater2BladePressure4SV,
        //Coater2OvenSV1             = Coater2OvenSV1,
        //Coater2OvenSV2             = Coater2OvenSV2,
        //Coater2OvenSV3             = Coater2OvenSV3,
        //Coater2OvenSV4             = Coater2OvenSV4,
        //Coater2OvenSV5             = Coater2OvenSV5
    };

    public override void CopyValue(string user, UserLevel level, PLCRecipe recipe)
    {
        //Updated                              = DateTime.Now;
        //Editor                               = user;
        //EditorLevel                          = level;
        //// Coater1
        ////Coater1StepIntervalCountSV = recipe.Coater1StepIntervalCountSV;
        //LotNameSV = recipe.LotNameSV;
        //PartNumberNameSV = recipe.PartNumberNameSV;
        //Coater1BakingTimeSV        = recipe.Coater1BakingTimeSV;
        //Coater1SubstrateWidthSV = recipe.Coater1SubstrateWidthSV;
        //Coater1InkWeightSV = recipe.Coater1InkWeightSV;
        //Coater1BladePressure1SV = recipe.Coater1BladePressure1SV;
        //Coater1BladePressure2SV  = recipe.Coater1BladePressure2SV;
        //Coater1BladePressure3SV  = recipe.Coater1BladePressure3SV;
        //Coater1BladePressure4SV   = recipe.Coater1BladePressure4SV;

        //Coater1OvenSV1 = recipe.Coater1OvenSV1;
        //Coater1OvenSV2 = recipe.Coater1OvenSV2;

        //// Coater2
        ////Coater2StepIntervalCountSV = recipe.Coater2StepIntervalCountSV;
        //Coater2BakingTimeSV      = recipe.Coater2BakingTimeSV;
        //Coater2InkWeightSV = recipe.Coater2InkWeightSV;
        //Coater2BladePressure1SV = recipe.Coater2BladePressure1SV;
        //Coater2BladePressure2SV  = recipe.Coater2BladePressure2SV;
        //Coater2BladePressure3SV  = recipe.Coater2BladePressure3SV;
        //Coater2BladePressure4SV   = recipe.Coater2BladePressure4SV;

        //Coater2OvenSV1 = recipe.Coater2OvenSV1;
        //Coater2OvenSV2 = recipe.Coater2OvenSV2;
        //Coater2OvenSV3 = recipe.Coater2OvenSV3;
        //Coater2OvenSV4 = recipe.Coater2OvenSV4;
        //Coater2OvenSV5 = recipe.Coater2OvenSV5;
    }

    public Dictionary<string, object> ToDictionary() => new()
                                                        {
    //{ nameof(RecipeName), RecipeName },
    //{ nameof(LotNameSV), LotNameSV },
    //{ nameof(PartNumberNameSV), PartNumberNameSV },
    ////{ nameof(Coater1StepIntervalCountSV), Coater1StepIntervalCountSV },
    //{ nameof(Coater1BakingTimeSV), Coater1BakingTimeSV },
    //{ nameof(Coater1SubstrateWidthSV), Coater1SubstrateWidthSV },
    //{ nameof(Coater1InkWeightSV), Coater1InkWeightSV },
    //{ nameof(Coater1BladePressure1SV), Coater1BladePressure1SV },
    //{ nameof(Coater1BladePressure2SV), Coater1BladePressure2SV },
    //{ nameof(Coater1BladePressure3SV), Coater1BladePressure3SV },
    //{ nameof(Coater1BladePressure4SV), Coater1BladePressure4SV },
    //{ nameof(Coater1OvenSV1), Coater1OvenSV1 },
    //{ nameof(Coater1OvenSV2), Coater1OvenSV2 },

    ////{ nameof(Coater2StepIntervalCountSV), Coater2StepIntervalCountSV },
    //{ nameof(Coater2BakingTimeSV), Coater2BakingTimeSV },
    //{ nameof(Coater2InkWeightSV), Coater2InkWeightSV },
    //{ nameof(Coater2BladePressure1SV), Coater2BladePressure1SV },
    //{ nameof(Coater2BladePressure2SV), Coater2BladePressure2SV },
    //{ nameof(Coater2BladePressure3SV), Coater2BladePressure3SV },
    //{ nameof(Coater2BladePressure4SV), Coater2BladePressure4SV },
    //{ nameof(Coater2OvenSV1), Coater2OvenSV1 },
    //{ nameof(Coater2OvenSV2), Coater2OvenSV2 },
    //{ nameof(Coater2OvenSV3), Coater2OvenSV3 },
    //{ nameof(Coater2OvenSV4), Coater2OvenSV4 },
    //{ nameof(Coater2OvenSV5), Coater2OvenSV5 }
                                                        };

    public bool SetByDictionary(Dictionary<string, string> dic)
    {
        var type = GetType();

        foreach (var kv in dic)
        {
            var p = type.GetProperty(kv.Key);
            if (p != null && p.CanWrite)
            {
                if (p.PropertyType == typeof(bool) && bool.TryParse(kv.Value, out var bo))
                {
                    p.SetValue(this, bo);

                    if ((bool)p.GetValue(this)! != bo)
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(byte) && byte.TryParse(kv.Value, out var b))
                {
                    p.SetValue(this, b);

                    if ((byte)p.GetValue(this)! != b)
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(short) && short.TryParse(kv.Value, out var s))
                {
                    p.SetValue(this, s);

                    if ((short)p.GetValue(this)! != s)
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(int) && int.TryParse(kv.Value, out var i))
                {
                    p.SetValue(this, i);

                    if ((int)p.GetValue(this)! != i)
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(float) && float.TryParse(kv.Value, out var f))
                {
                    p.SetValue(this, f);

                    if (((float)p.GetValue(this)!).ToString("0.0") != f.ToString("0.0"))
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(double) && double.TryParse(kv.Value, out var d))
                {
                    p.SetValue(this, d);

                    if (((double)p.GetValue(this)!).ToString("0.0") != d.ToString("0.0"))
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(string))
                {
                    p.SetValue(this, kv.Value);

                    if ((string)p.GetValue(this)! != kv.Value)
                    {
                        return false;
                    }
                }
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    public bool SetByDictionary(Dictionary<string, object> dic)
    {
        var type = GetType();

        foreach (var kv in dic)
        {
            var p = type.GetProperty(kv.Key);
            if (p != null && p.CanWrite)
            {
                if (p.PropertyType == typeof(bool) && kv.Value is bool bo)
                {
                    p.SetValue(this, bo);

                    if ((bool)p.GetValue(this)! != bo)
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(byte) && kv.Value is byte b)
                {
                    p.SetValue(this, b);

                    if ((byte)p.GetValue(this)! != b)
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(short) && kv.Value is short s)
                {
                    p.SetValue(this, s);

                    if ((short)p.GetValue(this)! != s)
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(int) && kv.Value is int i)
                {
                    p.SetValue(this, i);

                    if ((int)p.GetValue(this)! != i)
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(float) && kv.Value is float f)
                {
                    p.SetValue(this, f);

                    if (((float)p.GetValue(this)!).ToString("0.0") != f.ToString("0.0"))
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(double) && kv.Value is double d)
                {
                    p.SetValue(this, d);

                    if (((double)p.GetValue(this)!).ToString("0.0") != d.ToString("0.0"))
                    {
                        return false;
                    }
                }
                else if (p.PropertyType == typeof(string) && kv.Value is string str)
                {
                    p.SetValue(this, str);

                    if ((string)p.GetValue(this)! != str)
                    {
                        return false;
                    }
                }
            }
            else
            {
                return false;
            }
        }

        return true;
    }
}