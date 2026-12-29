using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace تحويل_العملات.Forms
{
    public partial class FavoritesForm : Form
    {
        public event Action<string, string> UseFavoritePairRequested;
        public FavoritesForm()
        {
            InitializeComponent();
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            DataTable table = new DataTable();

            // إنشاء بيانات العمودين
            table.Columns.Add("FromCurrency");
            table.Columns.Add("ToCurrency");

            // قراءة أزواج العملات من قائمة المفضلة
            foreach (Tuple<string, string> pair
                in MainForm.FavoritePairs)
            {
                table.Rows.Add(pair.Item1, pair.Item2);
            }

            // عرض البيانات في الجدول المصمم يدويًا
            dgvFavorites.DataSource = table;

            // تحديث التعليمات
            if (MainForm.FavoritePairs.Count == 0)
            {
                lblInstruction.Text =
                    "لا توجد أزواج عملات مفضلة حتى الآن.";
            }
            else
            {
                lblInstruction.Text =
                    "انقر مرتين على الصف لاستخدام الزوج.";
            }
        }


        private void UseSelectedPair()
        {
            // التأكد من تحديد صف
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show(
                    "يرجى تحديد زوج العملات أولاً.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // قراءة العملة المصدر
            string fromCode =
                dgvFavorites.CurrentRow.Cells["FromCurrency"]
                .Value.ToString();

            // قراءة العملة الهدف
            string toCode =
                dgvFavorites.CurrentRow.Cells["ToCurrency"]
                .Value.ToString();

            // إرسال العملتين إلى MainForm
            UseFavoritePairRequested?.Invoke(fromCode, toCode);
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void dgvFavorites_CellDoubleClick(
    object sender,
    DataGridViewCellEventArgs e)
        {
            // تجاهل النقر على رؤوس الأعمدة
            if (e.RowIndex < 0)
                return;

            UseSelectedPair();
        }

        private void btnDeleteFavorite_Click(object sender, EventArgs e)
        {
            // التأكد من تحديد صف
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show(
                    "يرجى تحديد زوج العملات المراد حذفه.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // قراءة العملتين من الصف المحدد
            string fromCode =
                dgvFavorites.CurrentRow.Cells["FromCurrency"]
                .Value.ToString();

            string toCode =
                dgvFavorites.CurrentRow.Cells["ToCurrency"]
                .Value.ToString();

            // البحث عن الزوج في قائمة المفضلة
            Tuple<string, string> selectedPair =
                MainForm.FavoritePairs.Find(
                    pair => pair.Item1 == fromCode &&
                            pair.Item2 == toCode
                );

            // حذف الزوج
            if (selectedPair != null)
            {
                MainForm.FavoritePairs.Remove(selectedPair);

                // تحديث الجدول
                LoadFavorites();

                MessageBox.Show(
                    "تم حذف زوج العملات بنجاح.",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }


        private void dgvFavorites_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDeleteFavorite_Click_1(object sender, EventArgs e)
        {

        }
    }
}
