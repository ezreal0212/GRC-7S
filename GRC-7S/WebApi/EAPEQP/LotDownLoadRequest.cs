using Microsoft.AspNetCore.Http.HttpResults;

namespace GRC7S.Api;

public class LotDownLoadRequest : EAPBaseRequest<LotDownLoadData>
{
    public LotDownLoadData data { get; set; } = null!;
}

public class LotDownLoadData
{
    public string partnumber { get; set; }
    public string pfCode { get; set; }
    public string pfName { get; set; }
    public string pfVersion { get; set; }
    public string formula { get; set; }
    public List<ParameterItem>? paraList { get; set; }
    public List<ParameterItem>? assistanceList { get; set; }
}

// 參數實體
public class ParameterItem
{
    public string? pCode { get; set; }
    public string? pName { get; set; }
    public int pType { get; set; }
    public string? pValue { get; set; }
    public string? fileName { get; set; }
    public double upperLimit { get; set; }
    public double lowerLimit { get; set; }
    public double specUpperLimit { get; set; }
    public double specLowerLimit { get; set; }
    public string? unitCode { get; set; }
    public string? unitName { get; set; }
}