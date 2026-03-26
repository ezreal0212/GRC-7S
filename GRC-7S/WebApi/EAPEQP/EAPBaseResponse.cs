namespace GRC7S.Api;

public class EAPBaseResponse
{
    public string code { get; set; } = "0000";
    public object? data { get; set; }
    public string? other { get; set; }

    public static EAPBaseResponse Success(object? data = null, string? message = null)
    {
        return new EAPBaseResponse
        {
            code = "0000",
            data = data,
            other = message
        };
    }

    public static EAPBaseResponse Fail(string message)
    {
        return new EAPBaseResponse
        {
            code = "0001",
            data = null,
            other = message
        };
    }
}