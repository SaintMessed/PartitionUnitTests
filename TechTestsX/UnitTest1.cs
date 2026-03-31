using Xunit;
using PartitionApp;

namespace PechTestsX
{
    public class PartitionTests
    {
        [Fact]
        public void Test_EqualPartition_ReturnsTrue()
        {
            int[] nums = { 1, 5, 11, 5 };
            Assert.True(Partition.CanPartition(nums));
        }

        [Fact]
        public void Test_NotPossible_ReturnsFalse()
        {
            int[] nums = { 1, 2, 3, 5 };
            Assert.False(Partition.CanPartition(nums));
        }

        [Fact]
        public void Test_SingleElement_ReturnsFalse()
        {
            int[] nums = { 10 };
            Assert.False(Partition.CanPartition(nums));
        }

        [Fact]
        public void Test_EmptyArray_ReturnsFalse()
        {
            int[] nums = { };
            Assert.False(Partition.CanPartition(nums));
        }

        [Fact]
        public void Test_LargeNumbers_ReturnsTrue()
        {
            int[] nums = { 100, 100, 100, 100 };
            Assert.True(Partition.CanPartition(nums));
        }

        // Функциональный тест
        [Fact]
        public void Functional_Test()
        {
            int[] nums = { 3, 3, 3, 3 };
            bool result = Partition.CanPartition(nums);

            Assert.True(result);
        }
    }
}