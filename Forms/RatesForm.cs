using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using تحويل_العملات.Models;
using تحويل_العملات.Services;

namespace تحويل_العملات.Forms
{
    public partial class RatesForm : Form
    {
        public RatesForm()
        {
            InitializeComponent();
            // تحديد نطاق التواريخ المتوفرة في ملفات JSON
            dtpDate.MinDate = new DateTime(2026, 12, 1);
            dtpDate.MaxDate = new DateTime(2026, 12, 5);

            // اختيار أحدث تاريخ متوفر
            dtpDate.Value = new DateTime(2026, 12, 5);

            // إعداد جدول العملات
            dgvRates.AutoGenerateColumns = true;
            dgvRates.ReadOnly = true;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvRates.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvRates.MultiSelect = false;
        }
        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                // إنشاء كائن من خدمة أسعار العملات
                CurrencyRateService service = new CurrencyRateService();

                // قراءة أسعار العملات حسب التاريخ المختار
                List<Currency> currencies =
                    service.GetRatesByDate(dtpDate.Value);

                // عرض العملات داخل الجدول
                dgvRates.DataSource = null;
                dgvRates.DataSource = currencies;

                // تغيير أسماء أعمدة الجدول
                dgvRates.Columns["Code"].HeaderText = "رمز العملة";
                dgvRates.Columns["Name"].HeaderText = "اسم العملة";
                dgvRates.Columns["Rate"].HeaderText = "سعر الصرف مقابل الدولار";

                // عرض عدد العملات
                lblCurrencyCount.Text =
                    "عدد العملات: " + currencies.Count;

                MessageBox.Show(
                    "تم استيراد أسعار العملات بنجاح.",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(
                    "لا يوجد ملف أسعار لهذا التاريخ.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء استيراد الأسعار: " + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
