using GPMVVM.Helpers;
using GPMVVM.Models;

namespace GRC7S.Models;

/// <summary>批次資訊</summary>

public class LotInfo : ObservableObject 
{

    public PLCRecipe Recipe
    {
        get => Get<PLCRecipe>();
        set => Set(value);
    }

    public string LotId
    {
        get => Get<string>();
        set => Set(value);
    }

    public string PartNumber
    {
        get => Get<string>();
        set => Set(value);
    }

    public string RecipeName
    {
        get => Get<string>();
        set => Set(value);
    }

    public DateTime StartTime
    {
        get => Get<DateTime>();
        set => Set(value);
    }

    public DateTime? EndTime
    {
        get => Get<DateTime?>();
        set => Set(value);
    }

    public int TotalQTY
    {
        get => Get<int>();
        set
        {
            Set(value);
            NotifyPropertyChanged(nameof(RemainingQTY));
        }
    }

    public int StartedQTY
    {
        get => Get<int>();
        set
        {
            Set(value);
            NotifyPropertyChanged(nameof(RemainingQTY));
        }
    }

    public int CompletedQTY
    {
        get => Get<int>();

        set
        {
            Set(value);
            NotifyPropertyChanged(nameof(RemainingQTY));
        }
    }

    public int RemainingQTY => TotalQTY - CompletedQTY;

    public string Status
    {
        get => Get<string>();
        set => Set(value);
    }
    // 🔵 站內狀態

    public bool InStation1 => Station1InCount > Station1OutCount;

    public bool InStation2 => Station2InCount > Station2OutCount;

    public bool InStation3 => Station3InCount > Station3OutCount;

    // 🔵 進板數

    public int Station1InCount
    {
        get => Get<int>();
        set
        {
            Set(value);
            NotifyPropertyChanged(nameof(InStation1));
        }
    }

    public int Station2InCount
    {
        get => Get<int>();
        set
        {
            Set(value);
            NotifyPropertyChanged(nameof(InStation2));
        }
    }

    public int Station3InCount
    {
        get => Get<int>();
        set
        {
            Set(value);
            NotifyPropertyChanged(nameof(InStation3));
        }
    }

    //  出板數

    public int Station1OutCount
    {
        get => Get<int>();
        set => Set(value);
    }

    public int Station2OutCount
    {
        get => Get<int>();
        set => Set(value);
    }

    public int Station3OutCount
    {
        get => Get<int>();
        set => Set(value);
    }

    //  站完成旗標

    public bool Station1Finished =>
    Station1OutCount >= TotalQTY;

    public bool Station2Finished =>
        Station2OutCount >= TotalQTY;

    public bool Station3Finished =>
        Station3OutCount >= TotalQTY;
 
}