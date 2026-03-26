using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC7S.Api;
public static class RecipeValidator
{
    /// <summary>
    /// 從 mi 中取得 dry_film_type 的值
    /// </summary>
    public static string? GetRecipeName(List<ParameterItem> mi)
    {
        if (mi == null) return null;

        var recipeItem = mi.FirstOrDefault(x =>
                x.pCode?.Equals("dry_film_type", StringComparison.OrdinalIgnoreCase) == true);

        return recipeItem?.pValue;
    }

    /// <summary>
    /// 驗證 double 類型參數
    /// </summary>
    public static void ValidateDouble(ParameterItem item, double min, double max, string displayName, List<string> errors)
    {
        if (!double.TryParse(item.pValue, out var val))
        {
            errors.Add($"{displayName} {item.pCode} 格式錯誤: {item.pValue}");
            return;
        }

        if (val < min || val > max)
        {
            errors.Add($"{displayName} {item.pCode} = {val} 超出範圍 ({min}~{max})");
        }
    }

    /// <summary>
    /// 驗證 int 類型參數
    /// </summary>
    public static void ValidateInt(ParameterItem item, int min, int max, string displayName, List<string> errors)
    {
        if (!int.TryParse(item.pValue, out var val))
        {
            errors.Add($"{displayName} {item.pCode} 格式錯誤: {item.pValue}");
            return;
        }

        if (val < min || val > max)
        {
            errors.Add($"{displayName} {item.pCode} = {val} 超出範圍 ({min}~{max})");
        }
    }

    /// <summary>
    /// 驗證 bool 類型參數
    /// </summary>
    public static void ValidateBool(ParameterItem item, string displayName, List<string> errors)
    {
        if (!bool.TryParse(item.pValue, out _) &&
            item.pValue != "0" &&
            item.pValue != "1")
        {
            errors.Add($"{displayName} {item.pCode} 格式錯誤: {item.pValue} (應為 true/false 或 0/1)");
        }
    }

    /// <summary>
    /// 驗證 string 類型參數（允許值清單）
    /// </summary>
    public static void ValidateString(ParameterItem item, string[] allowedValues, string displayName, List<string> errors)
    {
        if (!allowedValues.Contains(item.pValue))
        {
            errors.Add($"{displayName} {item.pCode} = {item.pValue} 不在允許值範圍內 ({string.Join(", ", allowedValues)})");
        }
    }
}
