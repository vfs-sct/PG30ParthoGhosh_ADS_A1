using System;
using System.Collections;
using System.Collections.Generic;

namespace ADS.A1
{
    public class DynamicArray<T> : IEnumerable<T>
    {
        private const int StartingCapacity = 4;

        private T[] items;
        private int count;

        public DynamicArray()
        {
            items = new T[StartingCapacity];
            count = 0;
        }

        public int Count => count;

        public int Capacity => items.Length;

        public T this[int index]
        {
            get {
                CheckBounds(index);
                return items[index];
            }
            set
            {
                CheckBounds(index);
                items[index] = value;
            } 
        }

        public void Add(T item)
        {            
            Grow();
            items[count] = item;
            count++;
        }

        public void Insert(int index, T item)
        {            
            if (index < 0 || index > Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            Grow();
            // We perform right shift to make space
            for (int idx = count; idx > index; idx--)
            {
                items[idx] = items[idx - 1];
            }

            items[index] = item;
            count++;
        }

        public void RemoveAt(int index)
        {
            CheckBounds(index);

            // perform left shift
            for (int idx = index+1; idx < count; idx++)
            {
                items[idx - 1] = items[idx];
            }
            count--;
            items[count] = default;
            
        }

        public void Clear()
        {
            for (int idx = 0; idx < count; idx++)
            {
                items[idx] = default;
            }

            count = 0;
        }

        public bool Contains(T item)
        {
            for (int idx = 0; idx < count; ++idx)
            {
                if (EqualityComparer<T>.Default.Equals(items[idx], item))
                {
                    return true;
                }

            }

            return false;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int idx = 0; idx < Count; ++idx)
            {
                yield return items[idx];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private void Grow()
        {
            if (Count == Capacity)
            {
                // Create a new array with double the size
                T[] newItems = new T[Capacity * 2];

                for (int idx = 0; idx < Count; idx++)
                { 
                    newItems[idx] = items[idx];
                }
                
                items = newItems;
            }
        }

        private void CheckBounds(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
        }
    }
}
