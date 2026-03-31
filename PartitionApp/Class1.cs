using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartitionApp
{
    public class Partition
    {
        public static bool CanPartition(int[] nums)
        {
            if (nums == null || nums.Length == 0)
                return false;

            int sum = 0;
            foreach (var num in nums)
                sum += num;

            if (sum % 2 != 0)
                return false;

            int target = sum / 2;
            bool[] dp = new bool[target + 1];
            dp[0] = true;

            foreach (var num in nums)
            {
                for (int i = target; i >= num; i--)
                {
                    dp[i] = dp[i] || dp[i - num];
                }
            }

            return dp[target];
        }
    }
}
