using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection.Emit;
using System.ServiceModel.Channels;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;

using GPMVVM.Helpers;
using GPMVVM.Models;
using GPMVVM.Models.SECS;
using GRC7S.Models;
using Serilog;
using GRC7S.Api;

namespace GRC7S;

public partial class Mediator : ObservableObject
{
    public LotInfo? SelectedLot
    {
        get => Get<LotInfo>();
        set => Set(value);
    }

    public PLCRecipe? SelectedRecipe
    {
        get => Get<PLCRecipe>();
        set => Set(value);

    }

    public ICommand MesSwitchCommand { get; private set; }

    public ICommand RemoteAddLotCommand { get; private set; }

    public ICommand RemoveLotCommand { get; private set; }

    public ICommand WriteRecipeCommand { get; private set; }

    public ICommand TogglePLC1PanelInCommand { get; private set; }

    public ICommand TogglePLC2PanelInCommand { get; private set; }

    public ICommand TogglePLC3PanelInCommand { get; private set; }

    private void InitCommand()
    {

        MesSwitchCommand = new RelayCommand(_ =>
        {
          
            if(PLC1.MesSwitch == 0)
            {
                PLC1.MesSwitch = 1;
            }
            else
            {
                PLC1.MesSwitch = 0;
            }

        });


        //測試用
        WriteRecipeCommand = new RelayCommand(async _ => {

            if (SelectedRecipe == null)
                return;


            //if (!AllClear)
            //{
            //    Log.Debug("WriteRecipe blocked: InnerPanel={InnerPanel}");
            //    DialogVM.Show(
            //        new Dictionary<Language, string>
            //        {
            //    { Language.EN, "Oven is not empty." },
            //     { Language.TW, "Oven is not empty." },
            //      { Language.CHS, "Oven is not empty." }
            //        },
            //        DialogMsgType.Normal
            //    );
            //    return;
            //}

            try
            {

                var task1 = TotalPLCVM.Coater1VM.WriteRecipe(SelectedRecipe);
                var task2 = TotalPLCVM.Coater2VM.WriteRecipe(SelectedRecipe);

                var result1 = await task1;
                var result2 = await task2;

                var message = "";

                message += $"第一站 : {(result1 ? "Success" : "Failed")}\n";
                message += $"第二三站 : {(result2 ? "Success" : "Failed")}";

                DialogVM.Show(
                    new Dictionary<Language, string>
                    {
                { Language.EN, message }
                    },
                    DialogMsgType.Normal
                );
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "WriteRecipe failed");

            }
            finally
            {
          
            }
        });



    }
  
}