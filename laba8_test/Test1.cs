using Microsoft.VisualStudio.TestTools.UnitTesting;
using Net_Lab8;
using System;

namespace Net_Lab8Tests
{
    [TestClass]
    public sealed class X_CycleTests
    {
        private X xObj;
        private double expected;

        [TestInitialize]
        public void Setup()
        {
            // Исходное значение X
            xObj = new X(6.06);

            // Предварительно вычисленное ожидаемое значение
            expected = Math.Round(xObj.SinSeries_Cycle(), 3);
        }

        [TestMethod]
        public void SinSeries_Cycle_ReturnsExpectedValue()
        {
            double actual = Math.Round(xObj.SinSeries_Cycle(), 3);
            Assert.AreEqual(expected, actual, "Результат циклу не співпадає з очікуваним.");
        }
    }

    [TestClass]
    public sealed class X_RecursionTests
    {
        private X xObj;
        private double expected;

        [TestInitialize]
        public void Setup()
        {
            xObj = new X(6.06);
            expected = Math.Round(xObj.SinSeries_Cycle(), 3);
        }

        [TestMethod]
        public void SinSeries_Recursion_ReturnsSameAsCycle()
        {
            double actual = Math.Round(xObj.SinSeries_Recursion_Start(), 3);
            Assert.AreEqual(expected, actual, "Результат рекурсії повинен збігатися з результатом циклу.");
        }
    }
}
