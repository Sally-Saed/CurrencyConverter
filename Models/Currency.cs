using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace تحويل_العملات.Models
{
    public class Currency
    {
        // رمز العملة
        public string Code { get; set; }

        // اسم العملة
        public string Name { get; set; }

        // سعر العملة مقابل الدولار
        public decimal Rate { get; set; }
    }
}