namespace GRC7S.Api;

public class EQPStatusResponse
{
    public int status { get; set; }
    public string? msg { get; set; }
}

public class EQPCodeResponse
{
    public int code { get; set; }
    public bool isSuccess { get; set; }
    public string? msg { get; set; }
    public object? data { get; set; }
}