using System.IO;
using GRC7S.Models;
using GPMVVM.Helpers;
using GPMVVM.Models;
using Serilog;

namespace GRC7S.ViewModels;

/// <summary>配方管理</summary>
public class RecipeControlViewModel : RecipeModel<PLCRecipe>
{

    private         Dictionary<string, int> RecipeTitles;
    public override RelayCommand            ExprotCommand { get; }
    public override RelayCommand            ImportCommand { get; }
    public override RelayCommand            SaveCommand   { get; }
    /// <summary>辨識是否可刪除配方(列表中有和輸入名相同的配方，且該配方無烤箱正在使用)</summary>
    public override bool DeleteEnable => SelectedRecipe != null;

    public RecipeControlViewModel(IDataBase<PLCRecipe> db, IDataBase<PLCRecipe> db_history, IDialogService dialog) : base(db, db_history, dialog)
    {
        var i = 0;
        RecipeTitles = new PLCRecipe().ToDictionary().Keys.ToDictionary(x => x, _ => i++);
     
        ExprotCommand = new RelayCommand(_ =>
                                         {
                                             var path = $"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\\Recipes";

                                             if (SavetoJson(path))
                                             {
                                                 dialog.Show(new Dictionary<Language, string>
                                                             {
                                                                 { Language.TW, $"檔案已輸出至\n{path}" },
                                                                 { Language.CHS, $"档案已输出至\n{path}" },
                                                                 { Language.EN, $"The file has been output to\n{path}" }
                                                             },
                                                             TimeSpan.FromSeconds(6));
                                             }
                                         });

        ImportCommand = new RelayCommand(async path =>
                                         {
                                             Standby = false;

                                             if (path is not string filepath || !File.Exists(filepath))
                                             {
                                                 Standby = true;
                                                 return;
                                             }

                                             var recipies = FastCSV.ReadFile<PLCRecipe>(filepath,
                                                                                        ',',
                                                                                        (recipe, col) =>
                                                                                        {
                                                                                            try
                                                                                            {
                                                                                                var dic    = RecipeTitles.ToDictionary(x => x.Key, x => col[x.Value]);
                                                                                                var result = recipe.SetByDictionary(dic);
                                                                                                return result;
                                                                                            }
                                                                                            catch (Exception ex)
                                                                                            {
                                                                                                Log.Debug(ex, "ImportRecipe Failed");
                                                                                                return false;
                                                                                            }
                                                                                        });

                                             var updates = 0;
                                             var adds    = 0;

                                             foreach (var recipe in recipies)
                                             {
                                                 try
                                                 {
                                                     if (recipe != null)
                                                     {
                                                         var old_recipe = Recipes?.FirstOrDefault(x => x.RecipeName == recipe.RecipeName);
                                                         var new_recipe = recipe.Copy(UserName, UserLevel);

                                                         if (old_recipe != null)
                                                         {
                                                             if (old_recipe.Equals(new_recipe))
                                                             {
                                                                 continue;
                                                             }

                                                             await RecipeCollection_History.AddAsync(old_recipe);
                                                             updates += 1;
                                                         }
                                                         else
                                                         {
                                                             adds += 1;
                                                         }

                                                         await RecipeCollection.UpsertAsync(x => x.RecipeName.Equals(new_recipe.RecipeName), new_recipe);
                                                     }
                                                 }
                                                 catch (Exception ex)
                                                 {
                                                     Log.Debug(ex, "ImportRecipe Failed");
                                                 }
                                             }

                                             await RefreshList(false);
                                             Standby = true;

                                             dialog.Show(new Dictionary<Language, string>
                                                         {
                                                             { Language.TW, $"{adds}個配方已新增\n{updates}個配方已更新" },
                                                             { Language.CHS, $"{adds}个配方已新增\n{updates}个配方已更新" },
                                                             { Language.EN, $"{adds}recipe{(adds > 1 ? "s" : "")} have been added\n{updates}recipe{(updates > 1 ? "s" : "")} have been updated" }
                                                         },
                                                         TimeSpan.FromSeconds(6));
                                         });

        SaveCommand = new RelayCommand(async delegate
                                       {
                                           var recipeModel = this;
                                           var flag3       = dialog != null;
                                           if (flag3)
                                           {
                                               flag3 = await dialog.Show(new Dictionary<Language, string>
                                                                         {
                                                                             { Language.TW, "即將儲存配方，確定儲存？" },
                                                                             { Language.CHS, "即将储存配方，确定储存？" },
                                                                             { Language.EN, "The recipe is going to save.\nAre you sure?" }
                                                                         },
                                                                         true);
                                           }

                                           if (flag3)
                                           {
                                               await recipeModel.Save(recipeModel.TypedName).ConfigureAwait(false);
                                               
                                           }
                                       });
    }

    public async Task<bool> Upsert(PLCRecipe? recipe)
    {
        Standby = false;

        var result = false;
        if (recipe != null)
        {
            var name = recipe.RecipeName;
            if (!string.IsNullOrEmpty(recipe.RecipeName))
            {
                try
                {
                    var TempSet = await RecipeCollection.FindAsync(x => x.RecipeName.Equals(name)).ConfigureAwait(false);

                    if (TempSet.Any())
                    {
                        if (!TempSet[0].Equals(recipe))
                        {
                            await RecipeCollection.UpsertAsync(x => x.RecipeName.Equals(name), recipe).ConfigureAwait(false);
                            await RecipeCollection_History.AddAsync(TempSet[0]).ConfigureAwait(false);
                        }
                    }
                    else
                    {
                        await RecipeCollection.AddAsync(recipe).ConfigureAwait(false);
                    }

                    result = true;
                }
                catch (Exception ex)
                {
                    Log.Debug(ex, "Upsert Recipe Failed");
                }

                await RefreshList(true).ConfigureAwait(false);
            }
        }

        Standby = true;

        return result;
    }

    public async Task<bool> Delete(string recipeName)
    {
        Standby = false;

        var result = false;

        try
        {
            await RecipeCollection.DeleteOneAsync(x => x.RecipeName.Equals(recipeName)).ConfigureAwait(false);
            await RecipeCollection_History.DeleteOneAsync(x => x.RecipeName.Equals(recipeName)).ConfigureAwait(false);

            result = true;
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "Delete Recipe Failed");
        }

        await RefreshList(true).ConfigureAwait(false);

        Standby = true;

        return result;
    }
}