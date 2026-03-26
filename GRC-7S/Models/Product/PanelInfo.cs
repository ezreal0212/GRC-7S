using GPMVVM.Helpers;
using GPMVVM.Models;
using MongoDB.Bson.Serialization.Attributes;

namespace GRC7S.Models;

[BsonIgnoreExtraElements]
/// /// <summary> Panel資訊存DB用 </summary>
public class PanelInfo 
{
    public string PanelId { get; set; } = string.Empty;

    public string BarcodeId { get; set; } = string.Empty;

    public string LotId { get; set; } = string.Empty;

    public string RecipeName { get; set; } = string.Empty;

    public DateTime StartTime { get; set; } = DateTime.Now;

    public DateTime? EndTime { get; set; }

    public string Status { get; set; } = string.Empty;
}