using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using GPMVVM.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.HttpSys;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;

using Serilog;
using GRC7S.Models;

namespace GRC7S.Api;
public class LocalServer
{

    public event Func<LotDownLoadRequest, Task<(int status, string msg)>>? LotDownLoadAction;

    private WebApplication? _app;
    private readonly IDataBase<EAPRecord> _EAPDB;

    public  LocalServer(IDataBase<EAPRecord> EAPDB)
    {
        _EAPDB = EAPDB;
    }

    public async Task StartAsync()
    {
        if (_app != null)
            return;

        var urlPrefix = "http://0.0.0.0:5001/";

        var builder = WebApplication.CreateBuilder();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        _app = builder.Build();

        _app.UseSwagger();
        _app.UseSwaggerUI();

        RegisterEndpoints(_app);

        _app.Urls.Add(urlPrefix);

        await _app.StartAsync();   //  不用 RunAsync
    }

    public async Task StopAsync()
    {
        if (_app == null)
            return;

        await _app.StopAsync();
        await _app.DisposeAsync();

        _app = null;
    }


    private void RegisterEndpoints(WebApplication app)
    {
        //塞各個endpoint

        // MES 配方參數下發設備
        app.MapPost("/LotDownLoad", async (LotDownLoadRequest req) => {
            try
            {
                Log.Logger.Debug($"[Received] POST /LotDownLoad");
                var jsonRequest = JsonSerializer.Serialize(req);
                Log.Logger.Debug($"[Request] {jsonRequest}");

                string partNumber = req.data?.partnumber ?? string.Empty;
             
                var jsonRequestConverted = System.Text.RegularExpressions.Regex.Unescape(jsonRequest);

                var requestRecord = new EAPRecord
                {
                    TimeStamp = DateTime.Now,
                    RecordType = "MESRequest",
                    Function = "配方下發",
                    LotId = partNumber,
                    JsonContent = jsonRequestConverted
                };
                _EAPDB.Add(requestRecord);

                EAPBaseResponse response;

                if (LotDownLoadAction == null)
                {
                    response = EAPBaseResponse.Fail("No handler");
                }
                else
                {
                    // 這裡修正：LotDownLoadAction 回傳 (int status, string msg)
                    var (status, msg) = await LotDownLoadAction.Invoke(req);

                    response = new EAPBaseResponse
                    {
                        code = status == 0 ? "0000" : "0001",
                        data = status == 0 ? 1 : null,
                        other = msg
                    };
                }

                var jsonResponse = JsonSerializer.Serialize(response);
             
                var jsonResponseConverted = System.Text.RegularExpressions.Regex.Unescape(jsonResponse);
                Log.Logger.Debug($"[Response] {jsonResponseConverted}");


                var responseRecord = new EAPRecord
                {
                    TimeStamp = DateTime.Now,
                    RecordType = "DeviceResponse",
                    Function = "配方下發",
                    JsonContent = jsonResponseConverted
                };
                _EAPDB.Add(responseRecord);

                return Results.Json(response);
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "LotDownLoad failed");
                var response = EAPBaseResponse.Fail(ex.Message);
                return Results.Json(response);
            }
        });

        app.MapPost("/test/empty", () => Results.Json(Success(0)));
    }




    /// <summary>
    /// 通用回傳參數 EQP->EAP
    /// </summary>
    /// <typeparam name="TContent"></typeparam>
    public class ServerCommonResponse
    {
        public int status { get; set; }
        public string msg { get; set; } = "";

    }


    private static ServerCommonResponse Success(int status, string? msg = null)
    {
        return new ServerCommonResponse
        {
            status = status,
            msg = msg ?? ""
        };
    }

    private static ServerCommonResponse Fail(string msg)
    {
        return new ServerCommonResponse
        {
            status = 1,
            msg = msg
        };
    }

    private static ServerCommonResponse Wait(string msg)
    {
        return new ServerCommonResponse
        {
            status = 2,
            msg = msg
        };
    }
}