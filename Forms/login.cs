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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // إخفاء كلمة المرور عند فتح الشاشة
            txtPassword.UseSystemPasswordChar = true;
        }

        // حدث تغيير كلمة المرور
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }


        // إظهار أو إخفاء كلمة المرور
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        // التحقق من بيانات تسجيل الدخول
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // قراءة بيانات المستخدم
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // التحقق من أن الحقول ليست فارغة
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "يرجى إدخال اسم المستخدم وكلمة المرور",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                // تحديد الحقل الفارغ
                if (string.IsNullOrWhiteSpace(username))
                {
                    txtUsername.Focus();
                }
                else
                {
                    txtPassword.Focus();
                }

                return;
            }

            // التحقق من صحة بيانات الدخول
            if (username == "Admin" && password == "123")
            {
                MessageBox.Show(
                    "تم تسجيل الدخول بنجاح",
                    "نظام تحويل العملات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // إخفاء شاشة تسجيل الدخول
                this.Hide();

                // فتح الشاشة الرئيسية
                using (MainForm mainForm = new MainForm())
                {
                    mainForm.ShowDialog();
                }

                // العودة إلى شاشة تسجيل الدخول
                this.Show();

                // مسح بيانات الدخول السابقة
                txtUsername.Clear();
                txtPassword.Clear();

                // إعادة إخفاء كلمة المرور
                chkShowPassword.Checked = false;
                txtPassword.UseSystemPasswordChar = true;

                // إعادة المؤشر إلى اسم المستخدم
                txtUsername.Focus();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة",
                    "خطأ في تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                // مسح كلمة المرور
                txtPassword.Clear();

                // إعادة المؤشر إلى حقل كلمة المرور
                txtPassword.Focus();
            }
        }
    }
    
}