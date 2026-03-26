using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC7S.Api;

public class RecipeTaskInfo
{
    public string lot_num { get; set; } = string.Empty;
    public string material_code { get; set; } = string.Empty;

    public int pnlqty { get; set; }
    public int? qty { get; set; }
    public int? setqty { get; set; }
    public int? coreboardqty { get; set; }

    public string? spec { get; set; }
    public string? matchseq { get; set; }
    public string? layercode { get; set; }
    public string? workorder { get; set; }
    public string? sequence { get; set; }

    public string? pnllength { get; set; }
    public string? pnlwidth { get; set; }
    public string? pnlthickness { get; set; }

    public List<RecipeCodeListItem> codelist { get; set; } = new();
    public List<RecipeMiItem> mi { get; set; } = new();
}

public class RecipeCodeListItem
{
    public string? side { get; set; }
    public List<RecipePnlItem> pnllist { get; set; } = new();
}

public class RecipePnlItem
{
    public string? pnlcode { get; set; } 
    public List<RecipeSetItem> setlist { get; set; } = new();
}

public class RecipeSetItem
{
    public string? setcode { get; set; } 
}

public class RecipeMiItem
{
    public string item_name { get; set; } = string.Empty;
    public string item_value { get; set; } = string.Empty;
    public string? item_type { get; set; }
}