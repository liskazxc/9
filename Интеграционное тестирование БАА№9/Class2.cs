using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Интеграционное_тестирование_БАА_9
{
    public class SystemCalculator
    {
        private MathModules m = new MathModules();

        public double Calculate(double x)
        {
            if (x <= 0)
            {
                // Ветвь для x <= 0
                double tanVal = m.Tan(x);
                double cosVal = m.Cos(x);
                double cscVal = m.Csc(x);
                double cotVal = m.Cot(x);

                double numerator = Math.Pow((tanVal * cosVal) - (cscVal * cosVal), 2);
                return numerator / cotVal;
            }
            else
            {
                // Ветвь для x > 0
                // Проверка, чтобы знаменатель не был равен 0 (происходит при x = 1, так как log5(1) = 0)
                if (Math.Abs(x - 1) < 1e-10)
                    throw new DivideByZeroException("Знаменатель log5(x)^3 равен 0 при x = 1");

                double log3 = m.Log(x, 3);
                double log2 = m.Log(x, 2);
                double log5 = m.Log(x, 5);
                double log10 = m.Log(x, 10);

                double numerator = log3 + log2;
                double denominator = Math.Pow(log5, 3);

                // В задании log10(x) прибавляется дважды: + log10(x) + log10(x)
                return (numerator / denominator) + log10 + log10;
            }
        }
    }
    internal class Class2
    {
    }
}
