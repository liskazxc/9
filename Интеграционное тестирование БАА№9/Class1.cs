using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Интеграционное_тестирование_БАА_9
{
    public class MathModules
    {
        public double Tan(double x) => Math.Tan(x);
        public double Cos(double x) => Math.Cos(x);

        // csc(x) = 1 / sin(x)
        public double Csc(double x)
        {
            double sin = Math.Sin(x);
            // Проверка для интеграционного теста
            if (Math.Abs(sin) < 1e-10)
                throw new DivideByZeroException("Sin(x) не может быть равен 0 для Csc(x)");
            return 1.0 / sin;
        }

        // cot(x) = 1 / tan(x)
        public double Cot(double x)
        {
            double tan = Math.Tan(x);
            if (Math.Abs(tan) < 1e-10)
                throw new DivideByZeroException("Tan(x) не может быть равен 0 для Cot(x)");
            return 1.0 / tan;
        }

        // Логарифм по произвольному основанию
        public double Log(double x, double baseVal)
        {
            if (x <= 0) throw new ArgumentException("Аргумент логарифма должен быть > 0");
            return Math.Log(x, baseVal);
        }
    }
    internal class Class1
    {
    }
}
