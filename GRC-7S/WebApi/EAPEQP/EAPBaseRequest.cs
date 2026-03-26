using Microsoft.AspNetCore.Http.HttpResults;

namespace GRC7S.Api;

/// <summary>
/// 通用請求參數 EAP->EQP
/// </summary>
/// <typeparam name="TContent"></typeparam>
public class EAPBaseRequest
{
    public string? code { get; set; }
    public object? other { get; set; }

}

/// <summary>
/// 通用請求參數
/// </summary>
/// <typeparam name="TData">資料類型</typeparam>
public class EAPBaseRequest<TData> : EAPBaseRequest where TData : class
{
    public TData? data { get; set; }
}

