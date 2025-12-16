using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Egysegteszt_VadLászló;

namespace Rectangle_Test
{
    [TestClass]
    public class RectangleAreaTests
    {
        [TestMethod]
        public void RectangleTestNormalNumbers()
        {
            var calc = new Rectangle();
            double result = calc.CalculateArea(5, 10);

            Assert.AreEqual(50, result);
        }

        [TestMethod]
        public void RectangleTestZeroHeight()
        {
            var calc = new Rectangle();
            double result = calc.CalculateArea(0, 10);

            Assert.AreEqual(0, result);
        }
        [TestMethod]
        public void RectangleTestZeroWidth()
        {
            var calc = new Rectangle();
            double result = calc.CalculateArea(10, 0);

            Assert.AreEqual(0, result);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RectangleNegativeHeight()
        {
            var calc = new Rectangle();
            double result = calc.CalculateArea(5, -10);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RectangleNegativeWidth()
        {
            var calc = new Rectangle();
            double result = calc.CalculateArea(-5, 10);
        }
        [TestMethod]
        public void RectangleTestLargeNumbers()
        {
            var calc = new Rectangle();
            double result = calc.CalculateArea(1000000, 2000000);

            Assert.AreEqual(2000000000000, result);
        }
        [TestMethod]
        public void RectangleTestNotWholeNumbers()
        {
            var calc = new Rectangle();
            double result = calc.CalculateArea(4.5, 8.2);

            Assert.AreEqual(36.9, result);
        }
    }
}
