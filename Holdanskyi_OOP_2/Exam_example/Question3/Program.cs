//---------------------------------------------------------------
//                 P175B123 for English students
//                 Exam sample task. Question3
//---------------------------------------------------------------

using System;
using System.IO;
using System.Text;

namespace Question3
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
        private NodeBook iP;     // pointer for interface

        /// <summary>
        /// Default constructor without parameters
        /// </summary>
        public DoublyLinkedListOfBooks()
        {
            this.head = null;
            this.tail = null;
            this.iP = null;
        }
        public void AddToFront(Book book)
        {
            NodeBook p = new NodeBook(book, head, null);
            if (head != null)
                head.Previous = p;
            else
                tail = p;
            head = p;
        }
        // TODO: Implement method by given header
        // Adds new element (book) to the end of doubly linked list
        public void AddToEnd(Book book)
        {
            NodeBook p = new NodeBook(book, null, tail);
            if (tail != null)
                tail.Next = p;
            else
                head = p;
            tail = p;
        }
        // ------------------Interface methods------------------
        public bool IsEmpty() { return head == null; }
        public Book GetData() { return iP.Data; }
        public void Start() { iP = head; }
        public void End() { iP = tail; }
        public bool Exists() { return iP != null; }
        public void Next() { iP = iP.Next; }
        public void Previous() { iP = iP.Previous; }


        // TODO: Implement method by given header
        // Removes element i.e node (value part  is equal to book) from doubly linked list
        public void RemoveElement(Book book)
        {
            for (NodeBook s = head; s != null; s = s.Next)
            {
                Book rem = s.Data;
                if (rem.Equals(book))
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
            Console.WriteLine("Enter length of title ");
            int n = int.Parse(Console.ReadLine());
            Remove(D, n);

            Print(D, "Data after removal");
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
            for (A.Start(); A.Exists(); A.Next())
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
            for (A.Start(); A.Exists(); A.Next())
            {
                Book b = A.GetData();
                //if(b.Title.Length>n)
                if (b.Title.IndexOf(" ", StringComparison.OrdinalIgnoreCase) > n ||
                    b.Title.IndexOf("-", StringComparison.OrdinalIgnoreCase) > n ||
                    b.Title.IndexOf(":", StringComparison.OrdinalIgnoreCase) > n)
                {
                    Book bookCopy = new Book(b.Title, b.iYear, b.numPages);
                    A.RemoveElement(bookCopy);
                }
            }
        }

    }
}
