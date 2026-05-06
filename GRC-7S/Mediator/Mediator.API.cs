using System.IO;
using System.Text;

using GPMVVM.Helpers;
using GPMVVM.Models;
using GRC7S.Models;
using Serilog;
using GRC7S.Api;

namespace GRC7S;

public partial class Mediator : ObservableObject
{

    private void InitAPI()
    {
        APIServer.LotDownLoadAction += HandleLotDownLoadAsync;  
    }

  

    //上位主動下發配方
    private async Task<(int status, string msg)> HandleLotDownLoadAsync(LotDownLoadRequest req)
    {
        try
        {
            // 1. 最先檢查 MES 模式
            if (PLC1.MesSwitch != 1)
            {
                Log.Warning($"下發配方失敗：請先切換機台為MES模式");
                DialogVM.Show(new Dictionary<Language, string>
            {
                { Language.CHS, $"下發配方失敗：請先切換機台為MES模式。" }
            });
                return (1, "下發配方失敗：請先切換機台為MES模式。");
            }

            var data = req.data;
            if (data == null)
                return (1, "data 為空");

            // === 在這裡先驗證原始資料，還沒建立 recipe ===
            var validationResult = ValidateRecipeTask(data);
            if (!validationResult.isValid)
            {
                string errorMessage = string.Join("； ", validationResult.errors);
                Log.Warning($"下發配方原始資料驗證失敗: {errorMessage}");

                DialogVM.Show(new Dictionary<Language, string>
                {
                    { Language.CHS, "下發配方內容有誤. " }
                });


                return (1, $"配方參數錯誤: {errorMessage}");

            }

            var recipe = BuildRecipeFromTask(data);


            // 檢查爐內是否有板 (任一段有板就算有板)
            bool hasPanel = !PLC1.LineClear || !PLC2.LineClear || PLC3.InnerPanelCount > 0;

            if (hasPanel)
            {
                // 比對配方參數是否與當前相同
                bool isParamsSame = TotalPLCVM.Coater1VM.VerifyRecipe(recipe) &&
                                TotalPLCVM.Coater2VM.VerifyRecipe(recipe) &&
                                TotalPLCVM.Coater3VM.VerifyRecipe(recipe);

                if (!isParamsSame)
                {
                    // 參數不同，要求清線
                    Log.Debug($"下發配方失敗：配方參數不同且爐內有板。");

                    DialogVM.Show(new Dictionary<Language, string>
                {
                    { Language.CHS, $"下發配方失敗，爐內有板，請先清線後再下發新配方。" }
                }, TimeSpan.FromSeconds(5));

                    return (1, "下發配方失敗，配方參數不同，且爐內有板，請先清線。");
                }

                // 參數相同，繼續執行寫入（會寫入全部，包含配方名稱/料號/油墨型號）
                Log.Debug($"配方參數與當前相同，繼續寫入配方");
            }

            // 寫入 PLC
            bool writeSuccess = await WriteRecipeToAllPLC(recipe);
            if (!writeSuccess)
            {
                Log.Warning($"寫入配方失敗: {data.partnumber}");

                DialogVM.Show(new Dictionary<Language, string>
            {
                { Language.CHS, "寫入配方失敗，請檢查 PLC 連線狀態" }
            });

                return (1, "寫入配方失敗");
            }

            DialogVM.Show(new Dictionary<Language, string>
            {
              { Language.CHS, $"配方下發成功，料號: {data.partnumber}" }
            });

            return (0, "成功");
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "Downrecipe failed");
            return (1, ex.ToString());
        }
    }

 
    // 寫入全部配方
    private async Task<bool> WriteRecipeToAllPLC(PLCRecipe recipe)
    {
        DialogVM.Show(new Dictionary<Language, string>
        {
            { Language.CHS, $"正在寫入配方" }
        });

        var tasks = new[]
    {
        TotalPLCVM.Coater1VM.WriteRecipe(recipe),
        TotalPLCVM.Coater2VM.WriteRecipe(recipe),
        TotalPLCVM.Coater3VM.WriteRecipe(recipe)
    };

        var results = await Task.WhenAll(tasks);
        var allSuccess = results.All(r => r);

        return allSuccess;
    }

    // 驗證上位配方內容
    private (bool isValid, List<string> errors) ValidateRecipeTask(LotDownLoadData task)
    {
        var errors = new List<string>();

        foreach (var item in task.paraList)
        {
            switch (item.pCode.ToLower())
            {
                // 基板寬度
                case "nt_gltb_001":
                    RecipeValidator.ValidateInt(item, 480, 530, "基板寬度", errors);
                    break;

                // 塞孔次數 (RC1 )
                case "nt_gltb_026":
                    RecipeValidator.ValidateInt(item, 0, 99, "RC1塞孔次數", errors);
                    break;

                // 墨重誤差值 (RC1/RC2/RC3)
                case "nt_gltb_003":  // RC1
                case "nt_gltb_009":  // RC2
                case "nt_gltb_016":  // RC3
                    RecipeValidator.ValidateDouble(item, 0.1, 2.0, "墨重誤差值", errors);
                    break;

                // 塗布次數 (RC1/RC2/RC3)
                case "nt_gltb_004":  // RC1
                case "nt_gltb_010":  // RC2
                case "nt_gltb_018":  // RC3
                    RecipeValidator.ValidateInt(item, 1, 99, "塗布次數", errors);
                    break;


                // 塗布速度 (RC1/RC2/RC3)
                case "nt_gltb_005":  // RC1
                case "nt_gltb_012":  // RC2
                case "nt_gltb_020":  // RC3
                    RecipeValidator.ValidateDouble(item, 0.5, 5.5, "塗布速度", errors);
                    break;

                // 入料下降速度 (RC1/RC2/RC3)
                case "nt_gltb_006":  // RC1
                case "nt_gltb_013":  // RC2
                case "nt_gltb_021":  // RC3
                    RecipeValidator.ValidateDouble(item, 5.00, 20.00, "入料下降速度", errors);
                    break;

                // DBAR刮刀壓力 (RC1/RC2/RC3)
                case "nt_gltb_007":  // RC1
                case "nt_gltb_014":  // RC2
                case "nt_gltb_022":  // RC3
                    RecipeValidator.ValidateDouble(item, 0.80, 3.00, "DBAR刮刀壓力", errors);
                    break;

                /// 烤箱溫度設定 (RC1/RC2/RC3)
                case "nt_gltb_008":  // RC1
                case "nt_gltb_015":  // RC2
                case "nt_gltb_024":  // RC3
                    RecipeValidator.ValidateDouble(item, 40.0, 160.0, "烤箱溫度設定", errors);
                    break;

                // 烘烤時間設定 (RC1/RC2/RC3)
                case "nt_gltb_027":  // RC1
                case "nt_gltb_028":  // RC2
                case "nt_gltb_023":  // RC3
                    RecipeValidator.ValidateDouble(item, 5.0, 99.0, "烘烤時間設定", errors);
                    break;
              
            }
        }

        // 檢查必要參數
        var requiredParams = new[] {
        "nt_gltb_001",
        "nt_gltb_002",
        "nt_gltb_003",
        "nt_gltb_004",
        "nt_gltb_005",
        "nt_gltb_006",
        "nt_gltb_007",
        "nt_gltb_008",
        "nt_gltb_009",
        "nt_gltb_010",
        "nt_gltb_012",
        "nt_gltb_013",
        "nt_gltb_014",
        "nt_gltb_015",
        "nt_gltb_016",
        "nt_gltb_018",
        "nt_gltb_020",
        "nt_gltb_021",
        "nt_gltb_022",
        "nt_gltb_023",
        "nt_gltb_024",
        "nt_gltb_026",
        "nt_gltb_027",
        "nt_gltb_028"
    };
        var receivedParams = task.paraList.Select(x => x.pCode.ToLower()).ToHashSet();

        foreach (var required in requiredParams)
        {
            if (!receivedParams.Contains(required))
            {
                errors.Add($"缺少必要參數: {required}");
            }
        }

        return (errors.Count == 0, errors);
    }


    //組配方 
    private PLCRecipe BuildRecipeFromTask(LotDownLoadData data)
    {
        var recipe = new PLCRecipe
        {
            RecipeName       = data.pfName,
            PartNumberNameSV = data.partnumber,
        };

        foreach (var item in data.paraList)
        {
            // 跳過空值或非數值參數（字串型除外）
            if (string.IsNullOrEmpty(item.pValue))
                continue;

            // 特殊處理：阻焊油墨型號（字串）
            if (item.pCode.ToLower() == "nt_gltb_002")
            {
                recipe.InkNameSV = item.pValue;
                continue;
            }

            // 數值參數解析
            if (!double.TryParse(item.pValue, out var val))
                continue;

            switch (item.pCode.ToLower())
            {
                // ========== RC1 參數 ==========
                case "nt_gltb_001":  // 基板寬度
                    recipe.SubstrateWidthSV = (short)val;
                    break;
                case "nt_gltb_003":  // RC1墨重誤差值
                    recipe.Coater1InkWeightTolerance = val;
                    break;
                case "nt_gltb_004":  // RC1塗布次數
                    recipe.Coater1CoatingTimes = (short)val;
                    break;
                case "nt_gltb_005":  // RC1塗布速度
                    recipe.Coater1CoatingSpeed = val;
                    break;
                case "nt_gltb_006":  // RC1入料下降速度
                    recipe.Coater1FeedingDownSpeed = val;
                    break;
                case "nt_gltb_007":  // RC1DBAR刮刀壓力
                    recipe.Coater1BladePressure1SV = val;
                    recipe.Coater1BladePressure2SV = val;
                    recipe.Coater1BladePressure3SV = val;
                    recipe.Coater1BladePressure4SV = val;
                    break;
                case "nt_gltb_008":  // RC1烤箱溫度設定
                    recipe.Coater1OvenSV1 = val;
                    recipe.Coater1OvenSV2 = val;
                    break;
                case "nt_gltb_026":  // RC1塞孔次數
                    recipe.Coater1PlugTimes = (short)val;
                    break;
                case "nt_gltb_027":  // RC1烘烤時間設定
                    recipe.Coater1BakingTimeSV = val;
                    break;

                // ========== RC2 參數 ==========
                case "nt_gltb_009":  // RC2墨重誤差值
                    recipe.Coater2InkWeightTolerance = val;
                    break;
                case "nt_gltb_010":  // RC2塗布次數
                    recipe.Coater2CoatingTimes = (short)val;
                    break;
                case "nt_gltb_012":  // RC2塗布速度
                    recipe.Coater2CoatingSpeed = val;
                    break;
                case "nt_gltb_013":  // RC2入料下降速度
                    recipe.Coater2FeedingDownSpeed = val;
                    break;
                case "nt_gltb_014":  // RC2塞孔刮刀壓力
                    recipe.Coater2BladePressure1SV = val;
                    recipe.Coater2BladePressure2SV = val;
                    recipe.Coater2BladePressure3SV = val;
                    recipe.Coater2BladePressure4SV = val;
                    break;
                case "nt_gltb_015":  // RC2烤箱溫度設定
                    recipe.Coater2OvenSV1 = val;
                    recipe.Coater2OvenSV2 = val;
                    break;
                case "nt_gltb_028":  // RC2烘烤時間設定
                    recipe.Coater2BakingTimeSV = val;
                    break;

                // ========== RC3 參數 ==========
                case "nt_gltb_016":  // RC3墨重誤差值
                    recipe.Coater3InkWeightTolerance = val;
                    break;
                case "nt_gltb_018":  // RC3塗布次數
                    recipe.Coater3CoatingTimes = (short)val;
                    break;
                case "nt_gltb_020":  // RC3塗布速度
                    recipe.Coater3CoatingSpeed = val;
                    break;
                case "nt_gltb_021":  // RC3入料下降速度
                    recipe.Coater3FeedingDownSpeed = val;
                    break;
                case "nt_gltb_022":  // RC3塞孔刮刀壓力
                    recipe.Coater3BladePressure1SV = val;
                    recipe.Coater3BladePressure2SV = val;
                    recipe.Coater3BladePressure3SV = val;
                    recipe.Coater3BladePressure4SV = val;
                    break;
                case "nt_gltb_023":  // RC3烘烤時間設定
                    recipe.Coater3BakingTimeSV = val;
                    break;
                case "nt_gltb_024":  // RC3烤箱溫度設定
                    recipe.Coater3OvenSV1 = val;
                    recipe.Coater3OvenSV2 = val;
                    recipe.Coater3OvenSV3 = val;
                    recipe.Coater3OvenSV4 = val;
                    recipe.Coater3OvenSV5 = val;
                    recipe.Coater3OvenSV6 = val;
                    recipe.Coater3OvenSV7 = val;
                    recipe.Coater3OvenSV8 = val;

                    break;
            }
        }

        return recipe;
    }


}