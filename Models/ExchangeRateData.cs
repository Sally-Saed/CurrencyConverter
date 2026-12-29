using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace تحويل_العملات.Models
{
    public class ExchangeRateData
    {
        // تاريخ أسعار العملات
        [JsonProperty("date")]
        public string Date { get; set; }

        // العملة الأساسية
        [JsonProperty("base")]
        public string Base { get; set; }

        // أسعار العملات
        [JsonProperty("rates")]
        public Dictionary<string, decimal> Rates { get; set; }
    }
}