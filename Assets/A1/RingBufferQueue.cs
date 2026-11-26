using System;

namespace ADS.A1
{
    public class RingBufferQueue<T>
    {
        private T[] items;
        private int head;
        private int count;
        private readonly bool canGrow;

        public RingBufferQueue(int capacity, bool canGrow = false)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }
            items = new T[capacity];
            head = 0;
            count = 0;
            this.canGrow = canGrow;
        }

        public int Count => count;

        public int Capacity => items.Length;

        public bool IsFull => Count == Capacity;

        public void Enqueue(T item)
        {
            
            if (IsFull)
            {

                if (canGrow)
                {
                    // We simply don't resize the items where we double the size
                    // and simply copy the content of old items. The items need to
                    // be copied in circular order in the ring buffer. This could be done by computing
                    // idx with (head + idx) % items.Length to access the data and store it in the correct
                    // idx in newItems.

                    T[] newItems = new T[items.Length * 2];
                    for (int indx = 0; indx < count; ++indx)
                    {
                        newItems[indx] = items[(head + indx) % items.Length]; 
                    }

                    items = newItems;
                    head = 0;
                }
                else // enqueing item in ring buffer which is full and can't grow is invalid 
                {
                    throw new InvalidOperationException();
                }
                
            }

            int idx = (head + Count) % Capacity;

            items[idx] = item;
            count++;

        }

        public T Dequeue()
        {
            // dequeing item from ring buffer which is empty is invalid 
            if (Count == 0)
            {
                throw new InvalidOperationException();                
            }

            // Get the value first which needs to be returned
            T value = items[head];

            // Move the head to next
            head = (head + 1) % Capacity;

            // Reduce ring buffer count
            count--;

            return value;

        }

        public T Peek()
        {
            // peeking from empty ring buffer is invalid 
            if (Count == 0)
            {
                throw new InvalidOperationException();
            }

            return items[head];
        }
    }
}
