using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Transactions;

namespace ReturnIndices
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Return Indices\n----------");

            int[] array = [20, 77, 22, 15];
            int target = 99;

            ReturnIndices(array,target);
        }

        public static void ReturnIndices(int[] array, int target)
        {
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[i] + array[j] == target)
                    {
                        Console.Write($"[{i},{j}]");
                    }
                }
            }

            
        }
    }
}






