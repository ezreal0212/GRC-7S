using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Policy;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Documents;
using GPMVVM.Models;
using Serilog;
using GRC7S.Models;
using GRC7S.ViewModels;
using StreamJsonRpc;


namespace GRC7S.Api;

public class ApiClient
{    
    private readonly HttpClient _client;
    private string _baseUrl;
    private readonly GlobalSettings _settings;
    private readonly IDataBase<EAPRecord> _EAPDB;

    private static readonly JsonSerializerOptions _jsonOptions =
        new()
        {
            PropertyNameCaseInsensitive = true
        };

    public ApiClient(GlobalSettings settings, IDataBase<EAPRecord> EAPDB)
    {
        
        _EAPDB = EAPDB;
        _settings = settings;

        var root = _settings.ApiBaseUrl.TrimEnd('/');
  
        _baseUrl = $"{root}/dataService/webapi/EQP/";

        //_baseUrl = "http://localhost:8081/dataService/webapi/EQP/";

        _client = new HttpClient { 
            BaseAddress = new Uri(_baseUrl ), 
            Timeout = TimeSpan.FromSeconds(15)
        };

    }


    /// <summary>
    /// 從 JSON 字串中提取批號
    /// </summary>
    private string? ExtractLotIdFromJson(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);

            // 嘗試從各種可能的路徑找到批號
            // 1. 直接找 lot_num (你的欄位名稱)
            if (doc.RootElement.TryGetProperty("lot_num", out var lotNum))
                return lotNum.GetString();
       

            // 3. 如果是在陣列中，找第一個物件的 lot_num
            if (doc.RootElement.ValueKind == JsonValueKind.Array && doc.RootElement.GetArrayLength() > 0)
            {
                var firstItem = doc.RootElement[0];
                if (firstItem.TryGetProperty("lot_num", out var arrayLotNum))
                    return arrayLotNum.GetString();
            }

            // 4. 如果是 response 結構，可能在 data.task_info 裡
            if (doc.RootElement.TryGetProperty("data", out var data))
            {
                if (data.TryGetProperty("task_info", out var taskInfo))
                {
                    if (taskInfo.TryGetProperty("lot_num", out var taskLotNum))
                        return taskLotNum.GetString();
                }
            }
        }
        catch (Exception ex)
        {
            Log.Logger.Debug(ex, "提取批號時發生錯誤");
        }

        return null;
    }

    /// <summary>傳送 JSON 格式資料</summary>
    /// 別的格式還沒寫

    public async Task<TResponse?> PostJsonAsync<TRequest, TResponse>(
        string endpoint,
        TRequest request,
        string functionName,  
        Action<string>? onError = null)
    {
        try
        {
            Log.Logger.Debug($"[POST] {endpoint}");
            var jsonRequest = JsonSerializer.Serialize(request);
            Log.Logger.Debug($"[Request] {jsonRequest}");


            var requestLotId = ExtractLotIdFromJson(jsonRequest);
            var requestRecord = new EAPRecord
            {
                TimeStamp = DateTime.Now,
                RecordType = "EQPEAPRequest",
                Function = functionName,  
                JsonContent = jsonRequest,
                LotId = requestLotId  // 存入批號

            };

            _EAPDB.Add(requestRecord);

            var response = await _client.PostAsJsonAsync(endpoint, request);
           
            var json = await response.Content.ReadAsStringAsync();
       
            Log.Logger.Debug($"[Response] {json}");

            // 記錄響應 - 嘗試抓批號
            var responseLotId = ExtractLotIdFromJson(json);
            var responseRecord = new EAPRecord
            {
                TimeStamp = DateTime.Now,
                RecordType = "EQPEAPResponse",
                Function = functionName,  
                JsonContent = json,
                LotId = responseLotId
            };

            _EAPDB.Add(responseRecord);

            if (!response.IsSuccessStatusCode)
            {
                Log.Logger.Debug($"HTTP {(int)response.StatusCode}");
                onError?.Invoke($"HTTP {(int)response.StatusCode}");
                return default;
            }

            return JsonSerializer.Deserialize<TResponse>(json, _jsonOptions);
        }
        catch (TaskCanceledException)
        {
            onError?.Invoke("Timeout");
            return default;
        }
        catch (Exception ex)
        {
            Log.Logger.Debug(ex, "API Error");
            onError?.Invoke(ex.Message);
            return default;
        }
    }



    //public Task<EQPClearFinishResponse?> EQP_ClearFinish(
    //  EQPClearFinishRequest request,
    //  Action<string>? onError = null)
    //{
    //    return PostJsonAsync<EQPClearFinishRequest, EQPClearFinishResponse>(
    //        "EqpClearFinish",
    //        request,
    //        onError);
    //}

    public Task<EQPClearFinishResponse?> EQP_ClearFinish(
     List<EQPClearFinishRequest> requests,
     Action<string>? onError = null)
    {
        return PostJsonAsync<List<EQPClearFinishRequest>, EQPClearFinishResponse>(
            "EqpClearFinish",
            requests,
            "清線通知",
            onError);
    }


    public Task<EQPAskDownTaskEventResponse?> EQP_AskDownTaskEvent(
    List<EQPAskDownTaskEventRequest> requests,  // 改成 List 陣列
    Action<string>? onError = null)
    {
        return PostJsonAsync<List<EQPAskDownTaskEventRequest>, EQPAskDownTaskEventResponse>(
            "askDownTaskEvent",
            requests,
            "請求配方",
            onError);
    }

}