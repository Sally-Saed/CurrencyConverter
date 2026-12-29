using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace تحويل_العملات
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // تفعيل المظهر المرئي للنوافذ
            Application.EnableVisualStyles();

            // ضبط إعدادات عرض النصوص
            Application.SetCompatibleTextRenderingDefault(false);

            // تشغيل شاشة تسجيل الدخول أولاً
            Application.Run(new تحويل_العملات.Forms.LoginForm());
        }
    }
}
