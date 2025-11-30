


using System.IO;
using System.Text;
using System;
 
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace prep_finals
{

    /// <summary>
    /// Class to store data about single book
    /// </summary>
    public class Book
    {
        //Auto-properties
        public string Title { get; set; }  // Title of bay (may contain multiple words)
        public int iYear { get; set; }  // Year of issue
        public int numPages { get; set; }  // Number of pages
        public Book(string Title = "", int iYear = 0, int numPages = 0)
        {
            this.Title = Title;
            this.iYear = iYear;
            this.numPages = numPages;
        }


        // Overriden method Equals()
        public override bool Equals(object myObject)
        {
            Book book = myObject as Book;
            return book.Title == Title;
        }

        // Overriden method GetHashCode()
        public override int GetHashCode()
        {
            return Title.GetHashCode();
        }

        public override string ToString()
        {
            string mLine;
            mLine = string.Format("{0, -20} {1, 4:d} {2, 6:d}",
                                    Title, iYear, numPages);
            return mLine;
        }
    }


    /// <summary>
    /// Container class implemented as doubly linked list without dummy elements 
    /// </summary>
    public sealed class DoublyLinkedListOfBooks
    {

        // Node class (stores data of Book and reference to next and previous element)
        private sealed class NodeBook
        {
            public Book Data { get; set; }
            public NodeBook Next { get; set; }
            public NodeBook Previous { get; set; }
            public NodeBook() { }

            public NodeBook(Book data,
                          NodeBook Next, NodeBook Previous)
            {
                this.Data = data;
                this.Next = Next;
                this.Previous = Previous;
            }
        }

        private NodeBook head;   // start address
        private NodeBook tail;   // end address
        //-----------dummy--
        private NodeBook headE;
        private NodeBook tailE;
        //------------------
        private NodeBook iP;     // pointer for interface

        /// <summary>
        /// Default constructor without parameters
        /// </summary>
        public DoublyLinkedListOfBooks()
        {
            this.head = new NodeBook(null, null, null);
            this.tail = new NodeBook(null, null, head);
            headE = tail;
            head.Next = tail;
            tailE = head;
            this.iP = null;
        }
        //dummy------------------------------
        public void AddToFront(Book book)
        {
            headE.Previous = new NodeBook(book, headE, head);
            headE = headE.Previous;
            head.Next = headE;
        }
        public void AddToEnd(Book book)
        {
            tailE.Next = new NodeBook(book, tail, tailE);
            tailE = tailE.Next;
            tail.Previous = tailE;
        }
        //dummy------------------------------

        // TODO: Implement method by given header
        // Adds new element (book) to the end of doubly linked list
        public void AddToFront(Book book)
        {
            NodeBook b = new NodeBook(book, head, null);
            if (head != null)
                head.Previous = b;
            else
                tail = b;
            head = b;
        }
        public void AddToEnd(Book book)
        {
            NodeBook b = new NodeBook(book, null, tail);
            if (tail != null)
                tail.Next = b;
            else
                head = b;
            tail = b;
        }


        // ------------------Interface methods------------------
        public bool IsEmpty() { return head == null; }
        public Book GetData() { return iP.Data; }
        public void Start() { iP = head.Next; }
        public void End() { iP = tail.Previous; }
        public bool ExistsNext() { return iP.Next != null; }
        public bool ExistsPrevious() { return iP.Previous != null; }
        public void Next() { iP = iP.Next; }
        public void Previous() { iP = iP.Previous; }

        public void Destroy()
        {
            while (head != null)
            {
                iP = head;
                head = head.Next;
                iP.Next = null;
                iP.Previous = null;
            }
            tail = iP = headE = tailE = head;
        }

        public void SelectionSort()
        {
            for (NodeBook s1 = head.Next; s1.Next != null; s1 = s1.Next)
            {
                NodeBook maxv = s1;
                for (NodeBook s2 = s1; s2.Next != null; s2 = s2.Next)
                {
                    if (maxv.Data >= s2.Data)
                        maxv = s2;
                }
                Book a = s1.Data;
                s1.Data = maxv.Data;
                maxv.Data = a;
            }
        }
        public void BubbleSort()
        {
            if (head.Next == null)
                return;
            bool swap = true;
            while (swap)
            {
                swap = false;
                NodeBook s = head;
                while (s.Next.Next != null)
                {
                    if (s.Next.Data >= s.Data)
                    {
                        Book a = s.Data;
                        s.Data = s.Next.Data;
                        s.Next.Data = a;
                        swap = true;
                    }
                    s = s.Next;
                }
            }
        }
        // TODO: Implement method by given header
        // Removes element i.e node (value part  is equal to book) from doubly linked list
        public void RemoveElement(Book book)
        {
            for (NodeBook s = head.Next; s.Next != null; s = s.Next)
            {
                Book b = s.Data;
                if (b.Equals(book))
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
            }
        }
        public void InsertBefore(Book b, Book Insertion)
        {
            NodeBook s = head.Next;
            while (s != null && s != tail)
            {
                if (s.Data != null && s.Data.Equals(b))
                {
                    NodeBook newB = new NodeBook(Insertion, iP.Next, iP);
                    iP.Next = newB;
                    iP = newB;
                }
                s = s.Next;
            }
        }
    }

    class Program
    {
        const string CFd = "Books.txt";

        static void Main(string[] args)
        {
            // TODO:
            // Prepare a sample data file (up to 10 lines)
            // Read contents of initial data to container class object D by creating a direct doubly linked list 
            // Print contents of initial data (container D) to console using table format 
            // Enter filter criteria n from keyboard
            // Remove books whose number of words in the book title is greater than n
            // Display contents of D after remove operation 
            DoublyLinkedListOfBooks D = Read(CFd);
            Print(D, "Initial data");
            Console.WriteLine("Enter value n:");
            int n = int.Parse(Console.ReadLine());
            Remove(D, n);
            Print(D, "D after removal");
        }

        /// <summary>
        /// Reads initial data
        /// </summary>
        /// <param name="fv">Name of the file/param>
        /// <returns>Doubly linked list of books</returns>
        static DoublyLinkedListOfBooks Read(string fv)
        {
            DoublyLinkedListOfBooks A = new DoublyLinkedListOfBooks();
            using (var file = new StreamReader(fv, Encoding.UTF8))
            {
                string mLine;
                while ((mLine = file.ReadLine()) != null)
                {
                    var parts = mLine.Split(';');
                    string Title = parts[0];
                    int iYear = Convert.ToInt32(parts[1]);
                    int numPage = Convert.ToInt32(parts[2]);
                    var Book = new Book(Title, iYear, numPage);
                    A.AddToEnd(Book);
                }
            }
            return A;
        }


        /// <summary>
        /// Print contents of doubly linked list to console
        /// </summary>
        /// <param name="A">Container object of book data</param>
        /// <param name="header">Label (note) above table</param>
        static void Print(DoublyLinkedListOfBooks A, string header)
        {
            Console.WriteLine(header);
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Title                Year    Pages ");
            Console.WriteLine("-----------------------------------");
            // Print using interface methods
            for (A.Start(); A.ExistsNext(); A.Next())
            {
                Console.WriteLine(A.GetData());
            }
            Console.WriteLine("----------------------------------\n");
        }

        // TODO: Implement method by given header
        /// <summary>
        /// Remove books whose number of words in the book title is greater than n 
        /// Valid delimiters for separating words in book title are: space (' '), hyphen ('-') and colon (':')
        /// </summary>
        /// <param name="A">Container object of book data</param>
        /// <param name="numWords">Filter criteria</param>
        static void Remove(DoublyLinkedListOfBooks A, int n)
        {
            for (A.Start(); A.ExistsNext(); A.Next())
            {
                Book s = A.GetData();
                if (s.Title.Length > n)
                {
                    Book newS = new Book(s.Title, s.iYear, s.numPages);
                    A.RemoveElement(newS);
                }
            }
        }
    }










}
