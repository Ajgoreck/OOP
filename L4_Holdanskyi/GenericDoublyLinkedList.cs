using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P5
{
    /// <summary> 
    /// Generic container class, implemented as doubly linked list 
    /// without dummy elements 
    /// </summary> 
    /// <typeparam name="T">Generic type parameters </typeparam> 
    public sealed class GenericDoublyLinkedList<T> : IEnumerable<T> where T : IComparable<T>, IEquatable<T>
    {

        private MyNode<T> head;          // start address 
        private MyNode<T> tail;          // end address 

        /// <summary> 
        /// Nested class for node of doubly linked list 
        /// </summary> 
        /// <typeparam name="T">Generic type</typeparam> 
        private sealed class MyNode<T> where T : IComparable<T>, IEquatable<T>
        {
            public T Data { get; set; }
            public MyNode<T> Next { get; set; }      // Address to next element 
            public MyNode<T> Previous { get; set; }    // Address to previous element 

            public MyNode(T data, MyNode<T> previous, MyNode<T> next)
            {
                Data = data;
                Previous = previous;
                Next = next;
            }
        }

        /// <summary> 
        /// Gets number of elements in doubly linked list (0 if no elements) 
        /// Expanded get access modifier 
        /// </summary> 
        public int Count
        {
            get
            {
                if (head == null)
                {
                    return 0;
                }
                int k = 0;
                for (MyNode<T> dd = head; dd != null; dd = dd.Next)
                    k++;
                return k;
            }
        }

        /// <summary> 
        /// Adds new element (node) to front of doubly linked list  
        /// </summary> 
        /// <param name="element">Element to be added (generic type)</param> 
        public void AddToFront(T element)
        {
            MyNode<T> p = new MyNode<T>(element, null, head);
            if (head != null)
                head.Previous = p;
            else
                tail = p;
            head = p;
        }

        /// <summary> 
        /// Adds new element (node) to end of doubly linked list  
        /// </summary> 
        /// <param name="element">Element to be added (generic type)</param> 
        public void AddToEnd(T element)
        {
            MyNode<T> p = new MyNode<T>(element, tail, null);
            if (head != null)
                tail.Next = p;
            else
                head = p;
            tail = p;
        }

        /// <summary> 
        /// Searches for an element in container 
        /// </summary> 
        /// <param name="element">Element to be searched (generic type)</param> 
        /// <returns>True if element is found in container; false otherwise</returns> 
        public bool Contains(IComparable<T> element)
        {
            bool t = false;
            for (MyNode<T> p = head; p != null; p = p.Next)
            {
                if (p.Data.Equals(element))
                    t = true;
            }
            return t;
        }

        /// <summary> 
        /// Enumerator (from head, moving by next) 
        /// </summary> 
        /// <returns>Elements of container class</returns> 
        public IEnumerator<T> GetEnumerator()
        {
            for (MyNode<T> p = head; p != null; p = p.Next)
            {
                yield return p.Data;
            }
        }
        /// <summary> 
        /// Enumerator (inner mechanic) 
        /// </summary> 
        IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }


        /// <summary> 
        /// Custom enumerator (from tail, moving by previous) 
        /// </summary> 
        /// <returns>Elements of container class</returns> 
        public IEnumerable<T> Reverse()
        {
            for (MyNode<T> p = tail; p != null; p = p.Previous)
            {
                yield return p.Data;
            }
        }

        /// <summary> 
        /// Selection sort algoritm (adapts CompareTo routine) 
        /// </summary> 
        public void Sort()
        {
            for (MyNode<T> s1 = head; s1 != null; s1 = s1.Next)
            {
                MyNode<T> maxv = s1;
                for (MyNode<T> s2 = s1; s2 != null; s2 = s2.Next)
                    if (s2.Data.CompareTo(maxv.Data) < 0)
                        maxv = s2;
                T St = s1.Data;
                s1.Data = maxv.Data;
                maxv.Data = St;
            }
        }

        /// <summary> 
        /// Removes element from container by value 
        /// </summary> 
        /// <param name="element">Element to be removed (generic type)</param> 
        public void Remove(T element)
        {
            MyNode<T> s = head;
            while (s != null)
            {
                if (s.Data.Equals(element))
                {
                    if (s == head)
                        head = head.Next;
                    if (s == tail)
                        tail = tail.Previous;
                    if (s.Previous != null)
                        s.Previous.Next = s.Next;
                    if (s.Next != null)
                        s.Next.Previous = s.Previous;
                }
                s = s.Next;
            }
        }
    }
}
