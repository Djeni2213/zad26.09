using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a list of nums: ");
            List<int> nums = Console.ReadLine().Split().Select(int.Parse).ToList();

            if (nums == null)
            {
                Console.WriteLine("Sum = 0; Average = 0.00");
                return;
            }

            int sum = 0;
            foreach (int num in nums)
            {
                sum += num;
            }
            double avg = (double)sum / nums.Count;
            Console.WriteLine("=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=.=");
            Console.WriteLine($"Sum = {sum}; Average = {avg:F2}");

            //Сложност: O(n)
        }
    }
}
