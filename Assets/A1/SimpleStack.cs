using System;
namespace ADS.A1
{
    public class SimpleStack<T>
    {
        private T[] items;
        private int top;
        

        public SimpleStack()
        {
            int capacity = 5;
            items = new T[capacity];
            top = -1;
        }

        public int Count => top + 1;

        public void Push(T item)
        {
            // Resize the array if stack is full
            if (top == items.Length - 1)
            { 
                Array.Resize(ref items, items.Length * 2);
            }

            // push item on top of stack
            items[++top] = item;
        }

        public T Pop()
        {
            // Returning from empty stack is invalid
            if (top < 0)
            {
                throw new InvalidOperationException();
            }

            // getting the value so that it could be returned
            T value = items[top];

            // Delete the top before reducing it
            items[top] = default;
            top--;

            return value;
        }

        public T Peek()
        {
            if (top < 0)
            {
                throw new InvalidOperationException();
            }
            return items[top];
        }
    }
}
