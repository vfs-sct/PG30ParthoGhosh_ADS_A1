using System;
using System.Collections;
using System.Collections.Generic;

namespace ADS.A1
{
    public class DoublyNode<T>
    {
        public T Value;
        public DoublyNode<T> Next;
        public DoublyNode<T> Prev;

        public DoublyNode(T value)
        {
            Value = value;
        }
    }

    public class DoublyLinkedList<T> : IEnumerable<T>
    {
        private DoublyNode<T> head;
        private DoublyNode<T> tail;
        private int count;

        public int Count => count;

        public T this[int index]
        {
            get {
                CheckBounds(index);
                DoublyNode<T> node = head;
                for (int idx = 0; idx < index; idx++)
                {
                    node = node.Next;
                }

                return node.Value;
            }
            set {
                CheckBounds(index);
                RemoveAt(index);
                Insert(index, value);
            }
        }

        public void AddFirst(T item)
        {
            var node = new DoublyNode<T>(item);

            // Empty list
            if (head == null)
            {
                head = node;
                tail = node;
            }
            else // List not empty
            {
                // Put head to node.Next
                node.Next = head;

                // Point head.Prev to node
                head.Prev = node;

                // Mark node as new hode
                head = node;

            }

            count++;
        }

        public void AddLast(T item)
        {
            var node = new DoublyNode<T>(item);

            // If empty list
            if (head == null)
            {
                head = node;
            }
            else 
            {
                // tails'next is node
                tail.Next = node;

                // node.prev is tail
                node.Prev = tail;
                
            }

            // Finally node is new tail
            tail = node;
            count++;
        }

        public void Insert(int index, T item)
        {

            if (index < 0 || index > Count)
            {
            
                throw new ArgumentOutOfRangeException(nameof(index));
            
            }

            if (index == 0) // First item
            {
                AddFirst(item);
                return;
            }

            if (index == count) // List is full
            {
                AddLast(item);
                return;
            }

            var node = new DoublyNode<T>(item);

            DoublyNode<T> n = head;
            for (int idx = 0; idx < index; idx++)
            {
               n = n.Next;
               
               // loop till index is reached

            }

            node.Prev = n.Prev;
            node.Next = n;
            n.Prev.Next = node;
            n.Prev = node;            
            count++;
        }

        public T RemoveFirst()
        {
            if (head == null) // if list empty then Remove first is invalid
            {
                throw new InvalidOperationException();
            }

            // Get the older head value to return.
            T value = head.Value;

            // Point to next to move the head
            head = head.Next;

            // This check is if the list was not a single node
            if (head!= null)
            {
                head.Prev = null;
            }
            else
            {
                // single node list so tail also needs to be updated
                tail = null;
            }

            count--;
            return value;
        }

        public T RemoveLast()
        {
            if (tail == null) // if list empty then Remove last is invalid
            {
                throw new InvalidOperationException();
            }

            // Get the older tail value to return.
            T value = tail.Value;

            // Point to prev to move the tail
            tail = tail.Prev;


            // This check is if the list was not a single node
            if (tail != null)
            {
                tail.Next = null;
            }
            else 
            {
                // single node list so head also needs to be updated
                head = null;
            }

            count--;
            return value;
        }

        public void RemoveAt(int index)
        {
            // Check whether index is in range
            CheckBounds(index);

            if (head == null) // empty list
            {
                return;
            }

            if (index == 0) // if we are removing first
            {
                RemoveFirst();
                return;
            }

            if (index == Count - 1) // if we are removing last
            {
                RemoveLast();
                return;
            }

            // Make a copy of head
            DoublyNode<T> node = head;
            for (int idx = 0; idx < index; idx++)
            {
                // loop till node which we want to delete
                node = node.Next;
            }

            // node.Prev.Next should be node.Next
            node.Prev.Next = node.Next;
            // node.Next.Prev should be node.Prev
            node.Next.Prev = node.Prev;

            count--;

        }

        public bool Contains(T item)
        {
            // Looping towards end
            for (DoublyNode<T> node = head; node!=null; node = node.Next)
            {
                // Check with equality comparator
                if (EqualityComparer<T>.Default.Equals(node.Value, item))
                {
                    return true;
                }

            }

            return false;
        }

        public void Clear()
        {
            // Both head and tail are assigned to null along with count to be 0
            head = null;
            tail = null;
            count = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for(var n = head; n != null; n = n.Next)
            {  yield return n.Value; }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private void CheckBounds(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
        }
    }

}
