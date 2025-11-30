using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace L3_Holdanskyi
{
    // Container class for storing nodes in singly linked list
    public sealed class MyLinkedList
    {
        // Nested class for node of linked list
        private sealed class MyNode
        {
            public Player Data { get; set; }
            public MyNode Next { get; set; }
            public MyNode() { }
            public MyNode(Player data, MyNode address)
            {
                this.Data = data;
                this.Next = address;
            }
        }
        private MyNode head; // start address
        private MyNode tail; //end address
        private MyNode iP;  //pointer for interface

        // Constructor: initialization of pointer values
        public MyLinkedList()
        {
            this.head = null;
            this.tail = null;
            this.iP = null;
        }

        // Gets data of electronic device
        public Player First() { return head.Data; }
        public Player Last() { return tail.Data; }

        // Gets number of elements in linked list (0 if no elements)
        public int Count
        {
            get
            {
                if (head == null)
                    return 0;
                int k = 0;
                for (MyNode dd = head; dd != null; dd = dd.Next)
                    k++;
                return k;
            }
        }

        // Adds new element (node) to front of linked list
        public void AddToFront(Player ED)
        {
            var p = new MyNode(ED, null);
            p.Next = head;
            head = p;
        }

        // Adds new element (node) to end of linked list
        public void AddToEnd(Player ED)
        {
            var p = new MyNode(ED, null);
            if (head != null)
            {
                tail.Next = p;
                tail = p;
            }
            else // if linked list is empty
            {
                head = p;
                tail = p;
            }
        }

        // Deletes nodes in entire linked list
        public void Destroy()
        {
            while (head != null)
            {
                iP = head;
                head = head.Next;
                iP.Next = null;
            }
            tail = iP = head; 
        }

        // Sets interface pointer (IP) to head
        public void Start() { iP = head; }

        // Moves interface pointer (IP) to next node
        public void Next() { iP = iP.Next; }

        // Checks if interface pointer (IP) is valid
        public bool Exists() { return iP != null; }

        // Searches if an element is found in container
        public bool Contains(Player myEd)
        {
            for (MyNode p = head; p != null; p = p.Next)
            {
                Player ed = p.Data;
                if (ed.Equals(myEd))
                    return true;
            }
            return false;
        }

        // Get data of element in linked list
        public Player GetData() { return iP.Data; }

        //Finds number of goals scored by players of the same team
        public double Sum()
        {
            double sum = 0;
            for(MyNode p = head; p != null; p=p.Next)
            {
                Player P = p.Data;
                sum += P.Goals;
            }
            return sum;
        }

        //Find average number of goals scored by one team
        public double Average()
        {
            double avg = 0;
            double c = 0;
            double sum = Sum();
            for (MyNode p = head; p != null; p = p.Next)
            {
                c++;
            }
            avg = sum / c;
            return avg;
        }

        // Sort data of linked list
        // Selection sort
        public void Sort()
        {
            for (MyNode s1=head; s1 != null; s1=s1.Next)
            {
                // Search for maxmimum value in range
                MyNode maxv = s1;
                for (MyNode s2 = s1; s2 != null; s2 = s2.Next)
                {
                    if (s2.Data >= maxv.Data)
                        maxv = s2;
                }
                //Swap of values (exchanging data parts)
                Player s = s1.Data;
                s1.Data = maxv.Data;
                maxv.Data = s;
            }
        }

        /// <summary>
        /// Removes chosen element from linked list
        /// </summary>
        /// <param name="P">Chosen element</param>
        public void Remove(Player P)
        {
            for (MyNode s1 = head; s1 != null; s1 = s1.Next)
            {
                if(s1.Data == P)
                {
                    // Store head node
                    MyNode temp = head, previous = null;
                    // If head node itself holds the value to be deleted
                    if (temp != null && temp.Data == P)
                    {
                        head = temp.Next; // Changed head
                        return;
                    }
                    // Search for the value to be deleted, keep track of the
                    // previous node as we need to change temp.next
                    while (temp != null && temp.Data != P)
                    {
                        previous = temp;
                        temp = temp.Next;
                    }
                    // If value was not present in linked list
                    if (temp == null) return;
                    // Unlink the node from linked list
                    previous.Next = temp.Next;
                }
            }
        }

        /// <summary>
        /// Inserts elements with number of goals greater than g to sorted linked list
        /// </summary>
        /// <param name="Insertion">Inserted linked list</param>
        /// <param name="g">given minimum value of goals to be inserted</param>
        public void Insert(MyLinkedList Insertion, int g)
        {
            for (Insertion.Start(); Insertion.Exists(); Insertion.Next())
            {
                Player p = Insertion.GetData();
                // Do not re-insert existing elements
                if (!this.Contains(p))
                {
                    MyNode n = new MyNode();
                    n.Data = p;
                    n.Next = null;
                    // if empty linked list
                    if (head == null) head = n;
                    else
                    {
                        if(p.Goals>g)
                        {
                            // if element is inserted to front
                            if (head.Data <= p)
                            {
                                n.Next = head;
                                head = n;
                            }
                            // Find location for insertion
                            else
                            {
                                MyNode s = head;
                                while (s != null && s.Next != null &&
                                 p <= s.Next.Data)
                                    s = s.Next;
                                // Insertion after s
                                n.Next = s.Next;
                                s.Next = n;
                            }
                        }
                    }
                }
            }
        }
    }
}
