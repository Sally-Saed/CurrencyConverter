using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using تحويل_العملات.Models;
using تحويل_العملات.Services;

namespace تحويل_العملات.Forms
{
    public partial class ConvertForm : Form
    {
        private Dictionary<string, decimal> rates;

        private CurrencyRateService rateService =
            new CurrencyRateService();

        private CurrencyConversionService conversionService =
            new CurrencyConversionService();

        private bool isLoading = false;
        private string preferredFrom;
        private string preferredTo;

        public ConvertForm() : this(null, null)
        {
        }

        public ConvertForm(string fromCode, string toCode)
        {
            InitializeComponent();

            preferredFrom = fromCode;
            preferredTo = toCode;

            txtResult.ReadOnly = true;

            LoadLatestRates();
        }

        private void LoadLatestRates()
        {
            try
            {
                isLoading = true;

                // تحميل أحدث ملف أسعار
                ExchangeRateData latestData =
                    rateService.GetLatestRatesData();

                // حفظ الأسعار في Dictionary
                rates = latestData.Rates;

                // تجهيز قائمة رموز العملات
                List<string> currencyCodes =
                    new List<string>(rates.Keys);

                currencyCodes.Sort();

                // وضع الدولار في بداية القائمة
                currencyCodes.Remove("USD");
                currencyCodes.Insert(0, "USD");

                // تعبئة قائمة العملة المصدر
                cmbFrom.DataSource =
                    new List<string>(currencyCodes);

                // تعبئة قائمة العملة الهدف
                cmbTo.DataSource =
                    new List<string>(currencyCodes);

                // تحديد العملات الافتراضية
                cmbFrom.SelectedItem = "USD";
                cmbTo.SelectedItem = "ILS";

                // عرض أحدث تاريخ للأسعار
                DateTime latestDate =
                    DateTime.ParseExact(
                        latestData.Date,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture
                    );

                lblLatestDate.Text =
                    "أحدث تاريخ للأسعار: " +
                    latestDate.ToString(
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture
                    );

                // إعداد حقل الناتج
                txtResult.Clear();

                // عرض سعر الصرف الافتراضي
                UpdateConversion();

            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر تحميل أحدث أسعار العملات:\n" + ex.Message,
                    "خطأ في تحميل الأسعار",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            finally
            {
                isLoading = false;
            }
        }
            private void UpdateConversion(){

            // التأكد من تحميل الأسعار واختيار العملتين
            if (rates == null ||
                cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
            {
                return;
            }

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            // الحصول على أسعار العملتين
            decimal fromRate = rates[fromCode];
            decimal toRate = rates[toCode];

            // حساب سعر صرف وحدة واحدة
            decimal exchangeRate =
                conversionService.GetExchangeRate(
                    fromRate,
                    toRate
                );

            lblExchangeRate.Text =
                "1 " + fromCode + " = " +
                exchangeRate.ToString(
                    "F6",
                    CultureInfo.InvariantCulture
                ) + " " + toCode;

            // إذا لم يُدخل المستخدم مبلغًا، نمسح الناتج
            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                txtResult.Clear();
                return;
            }

            decimal amount;

            // التحقق من أن المبلغ رقم صحيح
            if (!TryReadAmount(txtAmount.Text, out amount))
            {
                txtResult.Clear();
                return;
            }

            // لا نقبل المبالغ السالبة
            if (amount < 0)
            {
                txtResult.Clear();
                return;
            }

            // إجراء عملية التحويل
            decimal result = conversionService.Convert(
                amount,
                fromRate,
                toRate
            );

               // عرض الناتج بأربع منازل عشرية
              txtResult.Text =
                result.ToString(
                    "F4",
                    CultureInfo.InvariantCulture
                ) + " " + toCode;
        }
        private bool TryReadAmount(string input, out decimal amount)
        {
            return decimal.TryParse(
                input,
                System.Globalization.NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount
            )
            ||
            decimal.TryParse(
                input,
                System.Globalization.NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out amount
            );
        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading)
                UpdateConversion();
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            if (!isLoading)
                UpdateConversion();
        }

        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoading)
                UpdateConversion();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null ||
        cmbTo.SelectedItem == null)
                return;

            string oldFrom = cmbFrom.SelectedItem.ToString();
            string oldTo = cmbTo.SelectedItem.ToString();

            cmbFrom.SelectedItem = oldTo;
            cmbTo.SelectedItem = oldFrom;

            UpdateConversion();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show(
                    "يرجى إدخال المبلغ المراد تحويله.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtAmount.Focus();
                return;
            }

            decimal amount;

            if (!TryReadAmount(txtAmount.Text, out amount) ||
                amount < 0)
            {
                MessageBox.Show(
                    "يرجى إدخال مبلغ رقمي صحيح وغير سالب.",
                    "قيمة غير صحيحة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtAmount.Focus();
                return;
            }

            try
            {
                UpdateConversion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر إجراء التحويل: " + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null ||
        cmbTo.SelectedItem == null)
            {
                MessageBox.Show(
                    "يرجى اختيار العملتين أولاً.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            // التحقق من عدم تكرار زوج العملات
            foreach (Tuple<string, string> pair
                in MainForm.FavoritePairs)
            {
                if (pair.Item1 == fromCode &&
                    pair.Item2 == toCode)
                {
                    MessageBox.Show(
                        "هذا الزوج موجود بالفعل في المفضلة.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }
            }

            // حفظ زوج العملات فقط
            MainForm.FavoritePairs.Add(
                new Tuple<string, string>(fromCode, toCode)
            );

            MessageBox.Show(
                "تمت إضافة زوج العملات إلى المفضلة بنجاح.",
                "نجاح",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
    
}
