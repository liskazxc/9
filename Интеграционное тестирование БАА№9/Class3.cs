using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Интеграционное_тестирование_БАА_9
{
    [TestFixture]
    public class IntegrationTests
    {
        private SystemCalculator calc;

        [SetUp]
        public void Setup()
        {
            calc = new SystemCalculator();
        }

        // ================= ВЕТВЬ x <= 0 =================
        [TestCase(-2, 4.083, 0.01)]
        [TestCase(-1, -0.062, 0.01)]
        public void Calculate_NegativeBranch_ReturnsCorrectResult(double x, double expected, double delta)
        {
            double actual = calc.Calculate(x);
            Assert.That(actual, Is.EqualTo(expected).Within(delta));
        }

        [Test]
        public void Calculate_XEqualZero_ThrowsDivideByZeroException()
        {
            // При x = 0 функция Csc(0) должна выдать ошибку (деление на 0)
            Assert.Throws<DivideByZeroException>(() => calc.Calculate(0));
        }

        // ================= ВЕТВЬ x > 0 =================
        // ИСПРАВЛЕНО: для x=2 точное значение 21.015
        [TestCase(2, 21.015, 0.01)]
        [TestCase(5, 5.185, 0.01)]
        public void Calculate_PositiveBranch_ReturnsCorrectResult(double x, double expected, double delta)
        {
            double actual = calc.Calculate(x);
            Assert.That(actual, Is.EqualTo(expected).Within(delta));
        }

        [Test]
        public void Calculate_XEqualOne_ThrowsDivideByZeroException()
        {
            // При x = 1 логарифм log5(1) = 0, а он в знаменателе (0^3 = 0) -> ошибка
            Assert.Throws<DivideByZeroException>(() => calc.Calculate(1));
        }
    }
    internal class Class3
    {
    }
}
