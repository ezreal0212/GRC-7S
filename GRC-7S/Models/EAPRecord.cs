using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using OfficeOpenXml.Table.PivotTable;


namespace GRC7S.Models
{

    public class EAPRecord 
    {
     
        /// <summary> 紀錄時間 </summary>
        public DateTime TimeStamp { get; set; }

        public string RecordType { get; set; }

        public string JsonContent { get; set; } = string.Empty;

        public string Function { get; set; } = string.Empty;

        public string? LotId { get; set; } = string.Empty;

        /// <summary> 內容 </summary>



        public EAPRecord()
        {
            TimeStamp = DateTime.Now;
            RecordType = "";
            JsonContent = "";
           
        }

        // 方便使用的建構函數
        public EAPRecord(string recordType, string jsonContent)
        {
            TimeStamp = DateTime.Now;
            RecordType = recordType;
            JsonContent = jsonContent;
          
        }
    }


  
}