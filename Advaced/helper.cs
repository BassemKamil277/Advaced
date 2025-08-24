using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced
{
    internal class helper
    {
        public static void ReverseArrayList<T>(List<T> array)
        {
            int left = 0;
            int right = array.Count - 1;

            while (left < right)
            {
                object? temp = array[left];
                array[left] = array[right];
                array[right] = (T)temp;

                left++;
                right--;
            }
        }

        public static List<int> EvenNumbers(List<int> numbers)
        {
            List<int> evens = new List<int>();
            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                    evens.Add(num);
            }
            return evens;

        }
    }
}
