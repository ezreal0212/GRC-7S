using GPMVVM.Helpers;
using GPMVVM.Models;
using MongoDB.Bson.Serialization.Attributes;

namespace GRC7S.Models;

[BsonIgnoreExtraElements]
public class ProductInfo 
{
    public string PanelId { get; set; } = string.Empty;

    public string LotId { get; set; } = string.Empty;

    public string PartNumber { get; set; } = string.Empty;

    public DateTime StartTime { get; set; } = DateTime.Now;

    public DateTime? EndTime { get; set; }

    public string Result { get; set; } = "--";

    public int EQPStation { get; set; }

    public bool IsDummy { get; set; } = false;

    // =====================================================
    // =================== Coater 1 ========================
    // =====================================================

    public double Coater1EmptyPanelWeight { get; set; }
    public double Coater1AfterCoaterWeight { get; set; }
    public double Coater1OilWeight { get; set; }

    public double Coater1LeftFrontDockerBar { get; set; }
    public double Coater1RightFrontDockerBar { get; set; }
    public double Coater1LeftRearDockerBar { get; set; }
    public double Coater1RightRearDockerBar { get; set; }

    public double Coater1CoatingSpeedSetting { get; set; }
    public double Coater1CoatingPressureSetting { get; set; }

    public double Coater1OvenPV1 { get; set; }

    public double Coater1OvenPV2 { get; set; }

    // =====================================================
    // =================== Coater 2 ========================
    // =====================================================

    public double Coater2EmptyPanelWeight { get; set; }
    public double Coater2AfterCoaterWeight { get; set; }
    public double Coater2OilWeight { get; set; }

    public double Coater2LeftFrontDockerBar { get; set; }
    public double Coater2RightFrontDockerBar { get; set; }
    public double Coater2LeftRearDockerBar { get; set; }
    public double Coater2RightRearDockerBar { get; set; }

    public double Coater2CoatingSpeedSetting { get; set; }
    public double Coater2CoatingPressureSetting { get; set; }

    public double GCPOvenPV1 { get; set; }

    public double GCPOvenPV2 { get; set; }

    public double GCPOvenPV3 { get; set; }

    public double GCPOvenPV4 { get; set; }

    public double GCPOvenPV5 { get; set; }


   
}