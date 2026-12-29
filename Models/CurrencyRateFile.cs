using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace تحويل_العملات.Models
{
    public class CurrencyRateFile
    {
        // تاريخ ملف الأسعار
        public string date { get; set; }

        // العملة المرجعية
        public string baseCurrency { get; set; }

        // أسعار العملات مقابل الدولار
        public Dictionary<string, decimal> rates { get; set; }
    }
}