using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advaced
{
    internal class FixedSizeList<T>
    {
        T[]? array;
        int count = 0;
        public int capacity { get; set; }
        public int Count => count;

        public FixedSizeList(int capacity)
        {
            this.capacity = capacity;
            array = new T[capacity];
            count = 0;
        }


        public void Add(T item)
        {
            if (count >= capacity)
                Console.WriteLine("List is full");

            array[count] = item;
            count++;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
                Console.WriteLine("Error");

            return array[index];

        }
    }
}
