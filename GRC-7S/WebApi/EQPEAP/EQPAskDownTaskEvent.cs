namespace GRC7S.Api;

public class EQPAskDownTaskEventRequest : EQPBaseRequest
{
  
    public string machine_type { get; set; } 
    public string? lot_num { get; set; } 
    public string pallet_num { get; set; }
}


public class EQPAskDownTaskEventResponse : EQPStatusResponse
{
  
    public AskDownRecipeData? data { get; set; }
}

public class AskDownRecipeData
{
    public RecipeTaskInfo? task_info { get; set; }
}

//public class AskDownRecipeTaskInfo
//{
//    public string lot_num { get; set; } = string.Empty;
//    public string material_code { get; set; } = string.Empty;

//    public int pnlqty { get; set; }
//    public int setqty { get; set; }
//    public int qty { get; set; }
//    public int coreboardqty { get; set; }

//    public string? spec { get; set; }
//    public string? sequence { get; set; }
//    public string? matchseq { get; set; }
//    public string? layercode { get; set; }
//    public string? workorder { get; set; }

//    public string? pnllength { get; set; }
//    public string? pnlwidth { get; set; }
//    public string? pnlthickness { get; set; }

//    public List<AskDownRecipeCodeListItem> codelist { get; set; } = new();
//    public List<AskDownRecipeMiItem> mi { get; set; } = new();
//}


//public class AskDownRecipeCodeListItem
//{
//    public string side { get; set; } = null!;
//    public List<AskDownRecipePnlItem> pnllist { get; set; } = new();
//}

//public class AskDownRecipePnlItem
//{
//    public string pnlcode { get; set; } = null!;
//    public List<AskDownRecipeSetItem> setlist { get; set; } = new();
//}

//public class AskDownRecipeSetItem
//{
//    public string setcode { get; set; } = null!;
//}

//public class AskDownRecipeMiItem
//{
//    public string item_name { get; set; } = null!;
//    public string item_value { get; set; } = null!;
//    public string? item_type { get; set; }
//}