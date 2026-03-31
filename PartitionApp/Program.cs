using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartitionApp
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 5, 11, 5 };

            bool result = Partition.CanPartition(nums);

            Console.WriteLine($"Можно разделить: {result}");
        }
    }
}
