using GPMVVM.Models;
using MongoDB.Bson.Serialization.Attributes;

namespace GRC7S.Models;

[BsonIgnoreExtraElements]
public class LogEvent : ILogData
{
    [LanguageTranslator("Event", "事件", "事件")]
    public string Description { get; set; } = string.Empty;

    [GPIgnore]
    [LanguageTranslator("Tag", "標籤", "标签")]
    public string TagCode { get; set; } = string.Empty;

    [LanguageTranslator("Type", "類型", "类型")]
    public EventType Type { get; set; }

    [LanguageTranslator("Value", "值", "值")]
    public object Value { get; set; } = string.Empty;

    [LanguageTranslator("Recorded", "紀錄時間", "纪录时间")]
    public DateTime AddedTime { get; set; }

    [LanguageTranslator("PLCTag", "站號", "站号")]
    public string PLCTag { get; set; } = string.Empty;

}