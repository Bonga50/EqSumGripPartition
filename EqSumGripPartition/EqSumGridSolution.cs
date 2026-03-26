using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace EqSumGripPartition
{
    internal class EqSumGridSolution
    {
        public bool CanPartitionGrid(int[][] grid)
        {
            BigInteger jaggedSum=0;
            for (int i = 0; i < grid.Length; i++)
            {
                for (int j = 0; j < grid[0].Length; j++)
                {
                    jaggedSum += grid[i][j];
                }
                
            }
            
            BigInteger tempSum = 0;
            for (int i = 0; i < grid.Length; i++)
            {
                for (int j = 0; j < grid[0].Length; j++)
                {
                    tempSum += grid[i][j];
                }

                if (jaggedSum - tempSum== tempSum)
                {
                    return true;
                }
                
            }
            BigInteger verticalSum = 0;
            for (int i = 0; i < grid[0].Length; i++)
            {
                for (int j = 0; j < grid.Length; j++)
                {
                    verticalSum += grid[j][i];
                }

                if (jaggedSum - verticalSum == verticalSum)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
