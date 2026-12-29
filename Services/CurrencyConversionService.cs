using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace تحويل_العملات.Services
{
    public class CurrencyConversionService
    {
        // حساب المبلغ بعد التحويل
        public decimal Convert(
            decimal amount,
            decimal fromRate,
            decimal toRate)
        {
            if (amount < 0)
                throw new System.ArgumentException(
                    "المبلغ لا يمكن أن يكون سالبًا.");

            if (fromRate <= 0 || toRate <= 0)
                throw new System.ArgumentException(
                    "أسعار العملات يجب أن تكون أكبر من صفر.");

            decimal result = amount * (toRate / fromRate);

            return result;
        }

        // حساب سعر صرف وحدة واحدة من العملة المصدر
        public decimal GetExchangeRate(
            decimal fromRate,
            decimal toRate)
        {
            if (fromRate <= 0 || toRate <= 0)
                throw new System.ArgumentException(
                    "أسعار العملات غير صالحة.");

            return toRate / fromRate;
        }
    }
}
