using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using تحويل_العملات.Models;
using System.Globalization;



namespace تحويل_العملات.Services
{
    public class CurrencyRateService
    {
        // قراءة أسعار العملات حسب التاريخ المحدد
        public List<Currency> GetRatesByDate(DateTime selectedDate)
        {
            // تحديد مسار مجلد Data
            string dataFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );

            // إنشاء اسم الملف حسب التاريخ
            string fileName = "rates_" +selectedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)+ ".json";

            // المسار الكامل للملف
            string filePath = Path.Combine(dataFolder, fileName);

            // التأكد من وجود الملف
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "لا يوجد ملف أسعار لهذا التاريخ."
                );
            }

            // قراءة محتوى ملف JSON
            string json = File.ReadAllText(filePath);

            // تحويل JSON إلى كائن ExchangeRateData
            ExchangeRateData data =
                JsonConvert.DeserializeObject<ExchangeRateData>(json);

            // التأكد من صحة البيانات
            if (data == null || data.Rates == null)
            {
                throw new Exception("ملف الأسعار غير صالح.");
            }

            // قائمة العملات الناتجة
            List<Currency> currencies = new List<Currency>();

            // تحويل كل عملة إلى كائن Currency
            foreach (var item in data.Rates)
            {
                currencies.Add(new Currency
                {
                    Code = item.Key,
                    Name = GetCurrencyName(item.Key),
                    Rate = item.Value
                });
            }

            return currencies;
        }

        // إرجاع الاسم العربي للعملة
        private string GetCurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "الدولار الأمريكي";
                case "ILS": return "الشيكل";
                case "JOD": return "الدينار الأردني";
                case "EGP": return "الجنيه المصري";
                case "SAR": return "الريال السعودي";
                case "AED": return "الدرهم الإماراتي";
                case "KWD": return "الدينار الكويتي";
                case "QAR": return "الريال القطري";
                case "BHD": return "الدينار البحريني";
                case "OMR": return "الريال العماني";
                case "TRY": return "الليرة التركية";
                default: return code;
            }
        }
        public ExchangeRateData GetLatestRatesData()
        {
            string dataFolder = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );

            if (!System.IO.Directory.Exists(dataFolder))
            {
                throw new System.IO.DirectoryNotFoundException(
                    "لم يتم العثور على مجلد Data."
                );
            }

            string[] files = System.IO.Directory.GetFiles(
                dataFolder,
                "rates_*.json"
            );

            ExchangeRateData latestData = null;
            DateTime latestDate = DateTime.MinValue;

            foreach (string file in files)
            {
                string json = System.IO.File.ReadAllText(file);

                ExchangeRateData data =
                    Newtonsoft.Json.JsonConvert
                    .DeserializeObject<ExchangeRateData>(json);

                if (data == null || data.Rates == null)
                    continue;

                DateTime currentDate;

                bool validDate = DateTime.TryParseExact(
                    data.Date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out currentDate
                );

                if (!validDate)
                    continue;

                // التحقق من أن الدولار هو العملة المرجعية
                if (data.Base != "USD")
                    continue;

                // التحقق من وجود الدولار بسعر 1
                if (!data.Rates.ContainsKey("USD") ||
                    data.Rates["USD"] != 1m)
                    continue;

                // التأكد من أن جميع الأسعار موجبة
                bool validRates = true;

                foreach (var rate in data.Rates)
                {
                    if (rate.Value <= 0)
                    {
                        validRates = false;
                        break;
                    }
                }

                if (!validRates)
                    continue;

                // الاحتفاظ بأحدث ملف
                if (currentDate > latestDate)
                {
                    latestDate = currentDate;
                    latestData = data;
                }
            }

            if (latestData == null)
            {
                throw new Exception(
                    "لم يتم العثور على ملف أسعار صالح."
                );
            }

            return latestData;
        }
    }
}