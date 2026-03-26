using System.Net;
using GRC7S.Models;
using GPMVVM.Models;

namespace GRC7S.ViewModels;

public class GlobalSettings : RecipeFileBase<GlobalSettings>
{

    public string PLCIP
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }

    public string ApiBaseUrl
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }

    public string MachineCode
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }


    public string LineCode
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }


    public string DataOutputPath
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }

    public string RecipeOutputPath
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }

    public string RecipeImportPath
    {
        get => Get<string>() ?? string.Empty;
        set => Set(value);
    }

    /// <summary>介面語言</summary>
    public Language Lng
    {
        get => Get<Language>();
        set => Set(value);
    }

    public int OvenCount
    {
        get => Get<int>();
        set => Set(value);
    }

    public int ClearLineCountdown
    {
        get => Get<int>();
        set
        {
            value = value switch
            {
                < 5 => 5,
                > 3600 => 3600,
                _ => value
            };

            Set(value);
        }
    }


    public int RecordDelay
    {
        get => Get<int>();
        set
        {
            value = value switch
            {
                < 1 => 1,
                > 60 => 60,
                _ => value
            };

            Set(value);
        }
    }

    public int ClearInputDelay
    {
        get => Get<int>();
        set
        {
            value = value switch
            {
                < 5 => 5,
                > 600 => 600,
                _ => value
            };

            Set(value);
        }
    }

    public Dictionary<PageId, UserLevel> PageMinLevels
    {
        get => Get<Dictionary<PageId, UserLevel>>() ?? new();
        set => Set(value);
    }

    public void SetPageMinLevel(PageId page, UserLevel level)
    {
        var dict = new Dictionary<PageId, UserLevel>(PageMinLevels);

        if (dict.TryGetValue(page, out var old) && old == level)
            return;

        dict[page] = level;
        PageMinLevels = dict;
    }



    public GlobalSettings() : base("Settings")
    {
        //CodeReaderName   = "Symbol Bar Code Scanner";
        PLCIP = new IPAddress(new byte[]
                              {
                                  192,
                                  168,
                                  3,
                                  39
                              }).ToString();
        ApiBaseUrl = "http://10.3.46.90:7667";
        MachineCode = "M100000009";
        LineCode = "M100000009";
        DataOutputPath   = "C:\\GPOutput";
        RecipeOutputPath = "C:\\GPRecipeOutput";
        RecipeImportPath = "C:\\GPOutput\\Recipe.csv";
        Lng              = Language.CHS;
        OvenCount        = 1;
        RecordDelay      = 1;
        ClearInputDelay  = 60;
        ClearLineCountdown = 5;

        PageMinLevels = new()
        {
            { PageId.Product, UserLevel.Manager },
            { PageId.Logs, UserLevel.Operator },
            { PageId.ProductHistory, UserLevel.Operator },
            { PageId.TemperatureHistory, UserLevel.Operator },
            { PageId.RecipeControl, UserLevel.Operator },                     
        };
    }

    public bool CanAccessPage(UserLevel userLevel, PageId page)
    {
        return PageMinLevels.TryGetValue(page, out var min)
            && userLevel >= min;
    }
}