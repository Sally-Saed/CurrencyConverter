using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Newtonsoft.Json.Linq;

namespace تحويل_العملات.Forms
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            // اعتماد التقويم الميلادي عند إنشاء عناصر الشاشة
            CultureInfo culture =
                (CultureInfo)CultureInfo.GetCultureInfo("en-US").Clone();

            culture.DateTimeFormat.Calendar = new GregorianCalendar();
            Thread.CurrentThread.CurrentCulture = culture;

            InitializeComponent();

            // تنسيق التاريخ بالميلادي
            dtpFromDate.Format = DateTimePickerFormat.Custom;
            dtpFromDate.CustomFormat = "dd/MM/yyyy";

            dtpToDate.Format = DateTimePickerFormat.Custom;
            dtpToDate.CustomFormat = "dd/MM/yyyy";

            // الفترة الافتراضية الموجودة في ملفات المشروع
            dtpFromDate.Value = new DateTime(2026, 12, 1);
            dtpToDate.Value = new DateTime(2026, 12, 5);

            SetupChart();
            LoadCurrencies();
        }

        // سجل سعر العملة في يوم محدد
        private class HistoryRecord
        {
            public DateTime Date { get; set; }
            public decimal Rate { get; set; }
        }

        // تحديد مجلد ملفات JSON
        private string GetDataFolder()
        {
            return Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );
        }

        // قراءة ملفات JSON الموجودة في مجلد Data
        private List<JObject> ReadJsonFiles()
        {
            List<JObject> jsonFiles = new List<JObject>();

            string folder = GetDataFolder();

            if (!Directory.Exists(folder))
            {
                MessageBox.Show(
                    "لم يتم العثور على مجلد Data.",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return jsonFiles;
            }

            string[] files = Directory.GetFiles(
                folder,
                "rates_*.json"
            );

            foreach (string file in files)
            {
                try
                {
                    string content = File.ReadAllText(file);
                    JObject json = JObject.Parse(content);

                    jsonFiles.Add(json);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "تعذر قراءة الملف: " +
                        Path.GetFileName(file) +
                        "\n" + ex.Message,
                        "خطأ في قراءة البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }

            return jsonFiles;
        }

        // تحميل العملات المتوفرة فعليًا من ملفات JSON
        private void LoadCurrencies()
        {
            cmbCurrency.Items.Clear();

            List<JObject> files = ReadJsonFiles();

            SortedSet<string> currencies =
                new SortedSet<string>();

            foreach (JObject json in files)
            {
                JObject rates = json["rates"] as JObject;

                if (rates == null)
                    continue;

                foreach (JProperty currency in rates.Properties())
                {
                    currencies.Add(currency.Name);
                }
            }

            // استبعاد USD لأنها العملة الأساسية
            currencies.Remove("USD");

            foreach (string currency in currencies)
            {
                cmbCurrency.Items.Add(currency);
            }

            // اختيار أول عملة متاحة تلقائيًا
            if (cmbCurrency.Items.Count > 0)
            {
                cmbCurrency.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show(
                    "لم يتم العثور على عملات داخل ملفات JSON.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // إعداد الرسم البياني
        private void SetupChart()
        {
            chartHistory.Series.Clear();
            chartHistory.ChartAreas.Clear();
            chartHistory.Legends.Clear();
            chartHistory.Titles.Clear();

            ChartArea area = new ChartArea("MainArea");

            area.AxisX.Title = "التاريخ";

            area.AxisY.Title =
                "عدد وحدات العملة مقابل دولار واحد";

            area.AxisX.LabelStyle.Format = "dd/MM";
            area.AxisX.Interval = 1;
            area.AxisX.IntervalType =
                DateTimeIntervalType.Days;

            area.AxisX.MajorGrid.Enabled = false;

            area.AxisY.LabelStyle.Format = "N4";

            area.AxisY.MajorGrid.LineColor =
                System.Drawing.Color.LightGray;

            chartHistory.ChartAreas.Add(area);

            chartHistory.BackColor =
                System.Drawing.Color.White;

            chartHistory.Titles.Add(
                "التغير التاريخي في أسعار العملات"
            );
        }

        // استخراج أسعار العملة من ملفات JSON
        private List<HistoryRecord> GetHistoryRecords(
            List<JObject> files,
            string currencyCode,
            DateTime fromDate,
            DateTime toDate)
        {
            List<HistoryRecord> records =
                new List<HistoryRecord>();

            foreach (JObject json in files)
            {
                // قراءة تاريخ الملف
                string dateText = json["date"]?.ToString();

                DateTime fileDate;

                bool validDate = DateTime.TryParseExact(
                    dateText,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out fileDate
                );

                if (!validDate)
                    continue;

                // تجاهل الملفات خارج الفترة المختارة
                if (fileDate.Date < fromDate.Date ||
                    fileDate.Date > toDate.Date)
                {
                    continue;
                }

                // التأكد من أن أساس الأسعار هو USD
                string baseCurrency =
                    json["base"]?.ToString();

                if (baseCurrency != "USD")
                    continue;

                JObject rates = json["rates"] as JObject;

                if (rates == null)
                    continue;

                // قراءة سعر العملة المختارة
                decimal currencyRate;

                bool validCurrencyRate = decimal.TryParse(
                    rates[currencyCode]?.ToString(),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out currencyRate
                );

                if (!validCurrencyRate || currencyRate <= 0)
                    continue;

                // ملفات المشروع أساسها USD.
                // قيمة rates تمثل عدد وحدات العملة مقابل دولار واحد.
                // لذلك نستخدم السعر مباشرة دون حساب المقلوب.
                decimal rateAgainstUsd = currencyRate;

                records.Add(new HistoryRecord
                {
                    Date = fileDate.Date,
                    Rate = rateAgainstUsd
                });
            }

            // ترتيب البيانات زمنيًا ومنع تكرار التاريخ
            return records
                .GroupBy(record => record.Date)
                .Select(group => group.First())
                .OrderBy(record => record.Date)
                .ToList();
        }

        // تنفيذ التحليل عند الضغط على زر عرض الرسم
        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (cmbCurrency.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "يرجى اختيار العملة أولاً.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;

            // التحقق من ترتيب التاريخين
            if (fromDate > toDate)
            {
                MessageBox.Show(
                    "تاريخ البداية يجب ألا يكون بعد تاريخ النهاية.",
                    "فترة غير صحيحة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string currencyCode =
                cmbCurrency.SelectedItem.ToString();

            // قراءة الملفات مرة واحدة لكل عملية تحليل
            List<JObject> files = ReadJsonFiles();

            List<HistoryRecord> records =
                GetHistoryRecords(
                    files,
                    currencyCode,
                    fromDate,
                    toDate
                );

            // لا توجد بيانات ضمن الفترة
            if (records.Count == 0)
            {
                ClearResults();

                MessageBox.Show(
                    "لا توجد بيانات فعلية للعملة " +
                    currencyCode +
                    " خلال الفترة المحددة.",
                    "لا توجد بيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            // حساب أعلى سعر وأقل سعر والمتوسط
            decimal maximumRate =
                records.Max(record => record.Rate);

            decimal minimumRate =
                records.Min(record => record.Rate);

            decimal averageRate =
                records.Average(record => record.Rate);

            // عدد الأيام التي تتوفر لها بيانات فعلية
            int daysCount = records.Count;

            // عرض النتائج بأربع خانات عشرية
            lblMaxRate.Text = maximumRate.ToString("N4");
            lblMinRate.Text = minimumRate.ToString("N4");
            lblAverageRate.Text = averageRate.ToString("N4");
            lblDaysCount.Text = daysCount.ToString();

            // رسم الأسعار الفعلية
            UpdateChart(records, currencyCode);
        }

        // تحديث الرسم البياني
        private void UpdateChart(
            List<HistoryRecord> records,
            string currencyCode)
        {
            chartHistory.Series.Clear();

            if (records == null || records.Count == 0)
                return;

            Series series = new Series(currencyCode);

            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;
            series.XValueType = ChartValueType.DateTime;

            // إضافة نقطة حقيقية لكل يوم متوفر
            foreach (HistoryRecord record in records)
            {
                series.Points.AddXY(
                    record.Date.ToOADate(),
                    (double)record.Rate
                );
            }

            chartHistory.Series.Add(series);

            ChartArea area =
                chartHistory.ChartAreas["MainArea"];

            // حساب حدود المحور الرأسي من البيانات الحقيقية
            double minRate =
                records.Min(record => (double)record.Rate);

            double maxRate =
                records.Max(record => (double)record.Rate);

            double difference = maxRate - minRate;

            double padding;

            if (difference == 0)
            {
                padding = Math.Max(
                    Math.Abs(minRate) * 0.01,
                    0.000001
                );
            }
            else
            {
                padding = difference * 0.15;
            }

            area.AxisY.Minimum = minRate - padding;
            area.AxisY.Maximum = maxRate + padding;
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "N4";

            // ضبط محور التاريخ
            area.AxisX.LabelStyle.Format = "dd/MM";
            area.AxisX.Interval = 1;
            area.AxisX.IntervalType =
                DateTimeIntervalType.Days;

            area.AxisX.Minimum =
                records.First().Date.ToOADate();

            area.AxisX.Maximum =
                records.Last().Date.ToOADate();

            area.AxisX.IsMarginVisible = false;
            area.AxisX.MajorGrid.Enabled = false;

            // عنوان الرسم حسب العملة المختارة
            chartHistory.Titles.Clear();

            chartHistory.Titles.Add(
                "التغير التاريخي لسعر " +
                currencyCode +
                " مقابل الدولار"
            );

            chartHistory.Invalidate();
        }

        // مسح النتائج عند عدم توفر بيانات
        private void ClearResults()
        {
            lblMaxRate.Text = "—";
            lblMinRate.Text = "—";
            lblAverageRate.Text = "—";
            lblDaysCount.Text = "—";

            chartHistory.Series.Clear();

            ChartArea area =
                chartHistory.ChartAreas["MainArea"];

            area.AxisY.Minimum = double.NaN;
            area.AxisY.Maximum = double.NaN;

            area.AxisX.Minimum = double.NaN;
            area.AxisX.Maximum = double.NaN;

            chartHistory.Invalidate();
        }
    }
}