using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an array of nums: ");
            int[] nums = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            Console.WriteLine();
            Console.Write("Enter the number you are searching for: ");
            int number = int.Parse(Console.ReadLine());

            bool found = false;

            foreach (int num in nums)
            {
                if (num == number)
                {
                    found = true;
                    break;
                }
            }
            Console.WriteLine("===================================================================");
            if (found == true)
            {
                Console.WriteLine($"{number} Exists in the List");
            }
            else
            {
                Console.WriteLine($"{number} Does not exist in the List");
            }

            //Сложност: O(n)
        }
    }
}
