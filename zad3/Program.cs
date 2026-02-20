using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an array of nums:");
            int[] nums = Console.ReadLine().Split().Select(int.Parse).ToArray();

            Console.WriteLine("====================================================");
            Console.Write("Enter the number you are looking for: ");
            int number = int.Parse(Console.ReadLine());

            int left = 0;
            int right = nums.Length - 1;
            bool found = false;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (nums[mid] == number)
                {
                    found = true;
                    break;
                }
                else if (nums[mid] < number)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            if (found == true)
            {
                Console.WriteLine($"{number} Exists in the List");
            }
            else
            {
                Console.WriteLine($"{number} Doesn't exists in the List");
            }

            //Сложност: O(log n)
        }
    }
}
