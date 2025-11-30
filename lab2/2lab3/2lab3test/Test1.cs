using dotaArrayTask;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace dotaArrayTask.Tests
{
    [TestClass]
    public class ArrayProcessorTests
    {
        [TestMethod]
        public void CheckHasZero_ReturnsTrue_WhenZeroExists()
        {
            int[] input = { 5, 5, 7 };

            bool result = ArrayProcessor.CheckHasZero(input);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CheckHasZero_ReturnsFalse_WhenZeroNotExists()
        {
            int[] input = { 1, 2, 3 };

            bool result = ArrayProcessor.CheckHasZero(input);

            Assert.IsFalse(result);
        }
    }
}
