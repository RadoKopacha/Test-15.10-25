using Izpitvane_11;
using Izpitvane_11._10;
namespace TestIfEven
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void TestWithNotEvenNumber()
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(5);
            Assert.AreEqual(result,false);
        }
        [Test]
        public void TestWithEvenNumber()
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(4);
            Assert.AreEqual(result, true);
        }
        [Test]
        public void TestWithZeroNumber()
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(0);
            Assert.AreEqual(result, true);
        }
        [Test]
        public void TestWithNegativeEVenNUmber()
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(-2);
            Assert.AreEqual(result, true);
        }

        [Test]
        public void TestWithNegativeNotEvenNUmber()
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(-5);
            Assert.AreEqual(result, false);
        }

        [TestCase(2, true)]
        [TestCase(68, true)]
        [TestCase(10, true)]
        public void TestNumbersWithTestCaseThatEven(int number, bool expected)
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(number);
            Assert.AreEqual(result, expected);
        }

        [TestCase(3)]
        [TestCase(57)]
        [TestCase(11)]
        public void TestNumbersWithTestCaseThatAreNotEven(int number)
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(number);
            Assert.AreEqual(result, false);
        }

        [TestCase(-2, true)]
        [TestCase(-68, true)]
        [TestCase(-10, true)]
        public void TestNegativeNumbersWithTestCaseThatEven(int number, bool expected)
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(number);
            Assert.AreEqual(result, expected);
        }
        [TestCase(-3, false)]
        [TestCase(-57, false)]
        [TestCase(-11, false)]
        public void TestNumbersNegativeWithTestCaseThatAreNotEven(int number, bool expected)
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(number);
            Assert.AreEqual(result, expected);
        }

        [TestCase(0, true)]
        public void TestIfZeroIsEven(int number, bool expected)
        {
            IsEven clas = new IsEven();
            bool result = clas.TestIfEven(number);
            Assert.AreEqual(result, expected);
        }

    }
}