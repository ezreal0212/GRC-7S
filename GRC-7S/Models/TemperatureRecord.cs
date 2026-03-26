using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;


namespace GRC7S.Models
{

    public class TemperatureRecord 
    {
     
        /// <summary> 紀錄時間 </summary>
        public DateTime TimeStamp { get; set; }

        /// <summary> 記錄溫度 </summary>
        public List<TemperatureData> TemperatureList { get; set; }


        public TemperatureRecord()
        {         
            TemperatureList = new List<TemperatureData>();
        }
    }


    public class TemperatureData
    {
        public string Data { get; set; } = "0";     
        public string Description { get; set; } = "";

        [BsonIgnore]
        public double DataValue
        {
            get
            {
                double.TryParse(Data, out var v);
                return v;
            }
        }

        public TemperatureData() { }

        public TemperatureData(string description, string data)
        {
            Description = description;
            Data = data;
        }
    }
}