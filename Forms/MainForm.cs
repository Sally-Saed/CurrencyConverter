using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace تحويل_العملات.Forms
{
    public partial class MainForm : Form
    {
        private bool isSidebarCollapsed = false;

        private const int ExpandedWidth = 230;
        private const int CollapsedWidth = 75;

        private Label sectionMessage;

        // قائمة أزواج العملات المفضلة
        public static List<Tuple<string, string>> FavoritePairs =
            new List<Tuple<string, string>>();

        public MainForm()
        {
            InitializeComponent();

            // تحديد زر الرئيسية عند فتح البرنامج
            SetActiveButton(btnHome);
        }

        // تمييز الزر النشط في القائمة الجانبية
        private void SetActiveButton(Button activeButton)
        {
            Button[] buttons =
            {
                btnHome,
                btnRates,
                btnConvert,
                btnFavorites,
                btnHistory,
                btnLogout
            };

            // إعادة الأزرار إلى اللون الطبيعي
            foreach (Button btn in buttons)
            {
                btn.BackColor = Color.FromArgb(27, 62, 96);
                btn.ForeColor = Color.White;
            }

            // تمييز الزر الذي تم اختياره
            activeButton.BackColor = Color.FromArgb(40, 116, 166);
            activeButton.ForeColor = Color.White;
        }

        // إظهار شاشة داخل لوحة المحتوى
        private void OpenChildForm(Form childForm)
        {
            RemoveSectionMessage();

            // جمع الشاشات الفرعية المفتوحة
            List<Form> oldForms = new List<Form>();

            foreach (Control control in pnlContent.Controls)
            {
                Form oldForm = control as Form;

                if (oldForm != null)
                {
                    oldForms.Add(oldForm);
                }
            }

            // إغلاق الشاشات الفرعية السابقة
            foreach (Form oldForm in oldForms)
            {
                pnlContent.Controls.Remove(oldForm);
                oldForm.Close();
                oldForm.Dispose();
            }

            // إزالة العناصر السابقة من لوحة المحتوى
            pnlContent.Controls.Clear();

            // إعداد الشاشة الجديدة
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);

            childForm.Show();
            childForm.BringToFront();
        }

        // فتح وإغلاق القائمة الجانبية
        private void ToggleSidebar()
        {
            Button[] buttons =
            {
                btnHome,
                btnRates,
                btnConvert,
                btnFavorites,
                btnHistory,
                btnLogout
            };

            if (isSidebarCollapsed)
            {
                // توسيع القائمة
                pnlSidebar.Width = ExpandedWidth;

                btnToggleMenu.Width = 210;
                btnToggleMenu.Text = "القائمة";

                foreach (Button btn in buttons)
                {
                    btn.Width = 210;
                }

                btnHome.Text = "الرئيسية";
                btnRates.Text = "أسعار العملات";
                btnConvert.Text = "تحويل العملات";
                btnFavorites.Text = "المفضلة";
                btnHistory.Text = "التحليل التاريخي";
                btnLogout.Text = "تسجيل الخروج";

                isSidebarCollapsed = false;
            }
            else
            {
                // تصغير القائمة
                pnlSidebar.Width = CollapsedWidth;

                btnToggleMenu.Width = 55;
                btnToggleMenu.Text = "☰";

                foreach (Button btn in buttons)
                {
                    btn.Width = 55;
                }

                btnHome.Text = "⌂";
                btnRates.Text = "≡";
                btnConvert.Text = "⇄";
                btnFavorites.Text = "★";
                btnHistory.Text = "↗";
                btnLogout.Text = "↪";

                isSidebarCollapsed = true;
            }
        }

        private void AddHomeControl(Control control)
        {
            if (control.Parent != null &&
                control.Parent != pnlContent)
            {
                control.Parent.Controls.Remove(control);
            }

            if (!pnlContent.Controls.Contains(control))
            {
                pnlContent.Controls.Add(control);
            }

            control.Visible = true;
        }

        // زر فتح وإغلاق القائمة
        private void btnToggleMenu_Click_1(object sender, EventArgs e)
        {
            ToggleSidebar();
        }

      
        // إزالة الرسالة من لوحة المحتوى
        private void RemoveSectionMessage()
        {
            if (sectionMessage != null)
            {
                pnlContent.Controls.Remove(sectionMessage);
                sectionMessage.Dispose();
                sectionMessage = null;
            }
        }

        // شاشة الرئيسية
        private void btnHome_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnHome);

            RemoveSectionMessage();

            // إغلاق أي شاشة فرعية مفتوحة
            List<Form> oldForms = new List<Form>();

            foreach (Control control in pnlContent.Controls)
            {
                Form oldForm = control as Form;

                if (oldForm != null)
                {
                    oldForms.Add(oldForm);
                }
            }

            foreach (Form oldForm in oldForms)
            {
                pnlContent.Controls.Remove(oldForm);
                oldForm.Close();
                oldForm.Dispose();
            }

            // تنظيف لوحة المحتوى
            pnlContent.Controls.Clear();

            // إعادة عناصر الشاشة الرئيسية
            AddHomeControl(lblWelcomeTitle);
            AddHomeControl(lblWelcomeMessage);
            AddHomeControl(lblDescription);
            AddHomeControl(lblInstructions);

            // التأكد من ظهور العناصر
            lblWelcomeTitle.Visible = true;
            lblWelcomeMessage.Visible = true;
            lblDescription.Visible = true;
            lblInstructions.Visible = true;
        }
        // شاشة أسعار العملات
        private void btnRates_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnRates);

            RatesForm ratesForm = new RatesForm();

            OpenChildForm(ratesForm);
        }

        // شاشة تحويل العملات
        private void btnConvert_Click(object sender, EventArgs e)
        {
            OpenConvertForm(null, null);
        }

        // فتح شاشة التحويل مع إمكانية تحديد زوج العملات
        private void OpenConvertForm(string fromCode, string toCode)
        {
            SetActiveButton(btnConvert);

            ConvertForm convertForm;

            if (fromCode == null || toCode == null)
            {
                convertForm = new ConvertForm();
            }
            else
            {
                convertForm = new ConvertForm(fromCode, toCode);
            }

            OpenChildForm(convertForm);
        }

        // شاشة العملات المفضلة
        private void btnFavorites_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnFavorites);

            FavoritesForm favoritesForm = new FavoritesForm();

            // استقبال زوج العملات عند اختياره من المفضلة
            favoritesForm.UseFavoritePairRequested +=
                OpenConvertWithFavoritePair;

            OpenChildForm(favoritesForm);
        }

        // فتح التحويل باستخدام زوج العملات المفضل
        private void OpenConvertWithFavoritePair(
            string fromCode,
            string toCode)
        {
            OpenConvertForm(fromCode, toCode);
        }

        // شاشة التحليل التاريخي
        private void btnHistory_Click(object sender, EventArgs e)
        {
            // تمييز زر التحليل التاريخي
            SetActiveButton(btnHistory);

            // إنشاء شاشة التحليل التاريخي
            HistoryForm historyForm = new HistoryForm();

            // عرض الشاشة داخل لوحة المحتوى
            OpenChildForm(historyForm);
        }

        // تسجيل الخروج
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من تسجيل الخروج؟",
                "تسجيل الخروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                FavoritePairs.Clear();

                this.Close();
            }
        }
    }
}