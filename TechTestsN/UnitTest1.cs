using NUnit.Framework;
using PartitionApp;

namespace TechTestsN
{
    public class PartitionTests
    {
        [Test]
        public void Test_EqualPartition_ReturnsTrue()
        {
            int[] nums = { 1, 5, 11, 5 };
            Assert.IsTrue(Partition.CanPartition(nums));
        }

        [Test]
        public void Test_NotPossible_ReturnsFalse()
        {
            int[] nums = { 1, 2, 3, 5 };
            Assert.IsFalse(Partition.CanPartition(nums));
        }

        [Test]
        public void Test_SingleElement_ReturnsFalse()
        {
            int[] nums = { 10 };
            Assert.IsFalse(Partition.CanPartition(nums));
        }

        [Test]
        public void Test_EmptyArray_ReturnsFalse()
        {
            int[] nums = { };
            Assert.IsFalse(Partition.CanPartition(nums));
        }

        [Test]
        public void Test_LargeNumbers_ReturnsTrue()
        {
            int[] nums = { 100, 100, 100, 100 };
            Assert.IsTrue(Partition.CanPartition(nums));
        }

        // Функциональный тест
        [Test]
        public void Functional_Test()
        {
            int[] nums = { 2, 2, 2, 2 };
            bool result = Partition.CanPartition(nums);

            Assert.IsTrue(result);
        }
    }
}