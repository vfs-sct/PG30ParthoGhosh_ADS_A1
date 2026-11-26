using System;
using System.Collections;
using System.Collections.Generic;

namespace ADS.Week2
{
    public class Node<T>
    {
        public T Value;
        public Node<T> Next;

        public Node(T value)
        {
            Value = value;
        }
    }

    public class SinglyLinkedList<T> : IEnumerable<T>
    {
        private Node<T> head;
        private Node<T> tail;
        private int count;

        public int Count => count;

        public void AddFirst(T item)
        {
           var newNode = new Node<T>(item);

           newNode.Next = head;
           head = newNode;

           if(tail == null)
           {
                tail = newNode;
           }
           count++;
            
        }

        public void AddLast(T item)
        {
            var newNode = new Node<T>(item);
            if (head == null) // empty list
            {
                head = newNode;                
            }
            else
            {
                tail.Next = newNode;
                
            }
            tail = newNode;
            count++;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (var n = head; n != null; n = n.Next)
            {
                yield return n.Value;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}   
