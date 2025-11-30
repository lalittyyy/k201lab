namespace testlab1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            int a = 5;
            int b = 6;
            int result = ConsoleApp1.Program.Example(a, b);
            Assert.AreEqual(11, result);

        }
    }
}
