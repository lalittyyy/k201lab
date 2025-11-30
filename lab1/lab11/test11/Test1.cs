using Microsoft.VisualStudio.TestTools.UnitTesting;
using o;

namespace oTests
{
    [TestClass]
    public class ProgramTests
    {
        [TestMethod]
        public void GetFirstAndLastDigit_Input357_Returns3And7()
        {
            // вхідні дані
            int d = 357;

            // очікувані вихідні дані
            int expected_d1 = 3;
            int expected_d2 = 74;

            // виклик методу
            var result = Program.GetFirstAndLastDigit(d);

            // перевірка результатів
            Assert.AreEqual(expected_d1, result.dogFirst);
            Assert.AreEqual(expected_d2, result.dogLast);
        }
    }
}