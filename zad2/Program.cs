using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an array of nums:");
            int[] nums = Console.ReadLine().Split().Select(int.Parse).ToArray();

            Console.WriteLine("==============================================================");
            Console.Write("Enter the number you want to put in:");
            int number = int.Parse(Console.ReadLine());

            int index = 0;
            while (index < nums.Length && nums[index] < number)
            {
                index++;
            }

            int[] result = new int[nums.Length + 1];

            for (int i = 0; i < index; i++)
            {
                result[i] = nums[i];
            }
            result[index] = number;

            for (int i = index; i < nums.Length; i++)
            {
                result[i + 1] = nums[i];
            }

            Console.WriteLine("-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-,-");
            Console.WriteLine("The array with the new num inserted:");
            Console.WriteLine(string.Join(" ", result));

            //Сложност: O(n)
        }
    }
}
