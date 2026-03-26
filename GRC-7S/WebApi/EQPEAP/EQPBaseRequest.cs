namespace GRC7S.Api;

/// <summary>
/// 通用請求參數 EQP->EAP
/// </summary>
public class EQPBaseRequest
{
    public string request_uuid { get; set; } = Guid.NewGuid().ToString();
    public string request_time { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    public string machine_code { get; set; } = string.Empty;
    public string line_code { get; set; } = string.Empty;

}
