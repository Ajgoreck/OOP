//----------------------------------------------------------
//             P175B123. CW2 example task
//----------------------------------------------------------

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.ConstrainedExecution;
using Microsoft.Win32;

/*
 * VIDKO:
 * Module code: 
*/

namespace CW2_ExampleTask_PRJ
{

    /// <summary>
    /// Enumerator: male, female
    /// </summary>
    enum Gender
    {
        Male = 1,
        Female = 2,
    }

    /// <summary>
    /// Class to store data about single author
    /// </summary>
    class Author
    {
        // Auto-properties
        public string authorName { get; set; }
        public string bookName { get; set; }
        public Gender Gender { get; set; }
        public string publishingHouse { get; set; }
        public double Price { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Author()
        {

        }

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        public Author(string author, string book,
                       Gender gender, string house, double Price)
        {
            authorName = author;
            bookName = book;
            Gender = gender;
            publishingHouse = house;
            this.Price = Price;
        }

        public override string ToString()
        {
            string line;
            line = string.Format("{0, -20} {1, 8}  {2, -8} {3, -10} {4, 6:f2}",
                authorName, bookName, Gender, publishingHouse, Price);
            return line;

        }

        // Overriden method Equals()
        public override bool Equals(object myObject)
        {
            Author author = myObject as Author;
            return author.authorName == authorName &&
                   author.bookName == bookName;
        }

        // Overriden method GetHashCode()
        public override int GetHashCode()
        {
            return authorName.GetHashCode() ^
                    bookName.GetHashCode();
        }

        // Overloaded operator >=
        public static bool operator >=(Author author1, Author author2)
        {
            int poz = String.Compare(author1.bookName, author2.bookName,
                                     StringComparison.CurrentCulture);
            if ((author1.Price > author2.Price) ||
                (Math.Abs(author1.Price - author2.Price) <= 0.001 && poz < 0))
                return true;
            else return false;
        }

        // Overloaded operator <=
        public static bool operator <=(Author author1, Author author2)
        {
            int poz = String.Compare(author1.bookName, author2.bookName,
                                     StringComparison.CurrentCulture);
            if ((author1.Price < author2.Price) ||
                (Math.Abs(author1.Price - author2.Price) <= 0.001 && poz > 0))
                return true;
            else return false;
        }
    }

    /// <summary>
    /// Container class
    /// Implemented as singly linked list of authors, without dummy elements
    /// </summary>
    sealed class LinkedListOfAuthors
    {

        // Declaration of pointers
        private NodeAuthor head;   // start address
        private NodeAuthor tail;   // end address
        private NodeAuthor iP;     // pointer for interface

        // TODO (0.4): implement functionality for node class (stores data of Author and reference to next element)
        // Define 2 consctructors (with and without parameters)
        private sealed class NodeAuthor
        {
            public Author Data { get; set; }
            public NodeAuthor Next { get; set; }
            public NodeAuthor (Author author, NodeAuthor adress)
            {
                this.Data = Data;
                this.Next = adress;
            }
        }

        // TODO (0.2): implement consturctor by the given header
        public LinkedListOfAuthors()
        {
            this.head = null;
            this.tail = null;
            this.iP = null;
        }

        // TODO (0.1): implement method by given header
        // Returns true if linked list is empty; false otherwise
        public bool IsEmpty()
        {
            // TODO: implement method
            return head == null;
            //throw new NotImplementedException();
        }

        // TODO (0.1): implement method by given header
        // Returns data (Author object) of first element in singly linked list
        public Author First()
        {
            // TODO: implement method
            return head.Data;
            //throw new NotImplementedException();
        }

        // TODO (0.2): implement method by given header
        // Returns number of elements in singly linked list
        public int Count()
        {
            // TODO: implement method
            if (head == null) { return 0; }
            else
            {
                int k = 0;
                for(NodeAuthor dd = head;  dd != null; dd = dd.Next)
                {
                    k++;
                }
                return k;
            }
            //throw new NotImplementedException();
        }

        //public int Count
        //{
        //    get
        //    {
        //        if (head == null)
        //            return 0;
        //        int k = 0;
        //        for (NodeAuthor dd = head; dd != null; dd = dd.Next)
        //            k++;
        //        return k;
        //    }
        //}
        //------------------------------------

        // TODO (0.3): implement method by given header
        // Adds new element (author) to the FRONT of singly linked list
        public void AddToFront(Author author)
        {
            var p = new NodeAuthor(author, null);
            p.Next = head;
            head = p;
        }

        // TODO (0.3): implement method by given header
        // Adds new element (author) to the END of singly linked list
        public void AddToEnd(Author author)
        {
            var p = new NodeAuthor (author, null);
            if (head != null)
            {
                tail.Next = p;
                tail = p;
            }
            else
            {
                head = p;
                tail = p;
            }
        }

        //-------------------------------------------------------
        //         Interface methods for navigation
        //-------------------------------------------------------

        // TODO (0.1): implement method by given header
        //  Start of the list is assigned to the interface pointer
        public void Start()
        {
            iP = head;
        }

        // TODO (0.1): implement method by given header
        // Moves interface pointer to next element
        public void Next()
        {
            iP = iP.Next;
        }

        //  TODO (0.1): implement method by given header
        //  Returns true if the interface pointer is not empty;false - otherwise
        public bool Exists()
        {
            // TODO: implement method
            return iP != null;
            //throw new NotImplementedException();
        }

        // TODO (0.1): implement method by given header
        // Returns data of interface pointer in linked list
        public Author GetData()
        {
            //TODO: implement method
            return iP.Data;
            //throw new NotImplementedException();
        }
        public void Destroy()
        {
            while (head != null)
            {
                iP= head;
                head = head.Next;
                iP.Next = null;
            }
            tail = iP = head;
        }
       
        public bool Contains(Author author)
        {
            for (NodeAuthor dd= head; dd != null; dd = dd.Next)
            {
                if(dd.Data.Equals(author))
                {
                    return true;
                }
            }
            return false;
        }

       
        // TODO (1): implement method by given header
        // Sorts elements by book price (in descending order) and name of book in alphabetic order
        // Adapts SelectionSort algorithm

        public void SelectionSort()
        {
            for (NodeAuthor dd= head; dd != null; dd = dd.Next)
            {
                NodeAuthor maxv = dd;
                for(NodeAuthor s2 = head; s2 != null; s2 = s2.Next)
                {
                    if (s2.Data >=  maxv.Data)
                    {
                        maxv = s2;
                    }
                }
                Author temp = dd.Data;
                dd.Data = maxv.Data;
                maxv.Data = temp;
            }
        }
        public void BubbleSort()
        {
            if (head == null) { return; }
            bool swap = true;
            while (swap)
            {
                swap = false;
                NodeAuthor s = head;
                while(s.Next != null)
                {
                    if(s.Next.Data >= s.Data)
                    {
                        Author temp = s.Data;
                        s.Data = s.Next.Data;
                        s.Next.Data = temp;
                        swap = true;
                    }
                    s = s.Next;
                }
            }
        }


        // TODO (1.5): implement method by given header
        // Returns the name of first most popular author and number of books published (bookCount) 
        public string MostPopular(out int bookCount)
        {
            // TODO: implement method
            bookCount = 0;
            string mostpopular = "";
            string temp = "";
            int tempcount;
            for (NodeAuthor dd = head; dd != null; dd = dd.Next)
            {
                tempcount = 0;
                Author a = dd.Data;
                temp = a.authorName;
                for (NodeAuthor p = dd; p != null; p = p.Next)
                {
                    if (p.Data.authorName.Equals(temp))
                    {
                        tempcount++;
                    }
                }
                if (tempcount > bookCount)
                {
                    mostpopular = temp;
                    bookCount = tempcount;
                }
            }
            return mostpopular;
            //throw new NotImplementedException();
        }

        // TODO (1.5): implement method by the given header
        // Inserts data of author (stored in object Insertion) after element of author a
        public void Insert(Author a, Author Insertion)
        {
            NodeAuthor current = head;
            NodeAuthor newnode = new NodeAuthor(Insertion, null);
            while (current != null)
            {
                if (current.Data.Equals(a))
                {
                    newnode.Next = current.Next;
                    current.Next = newnode;
                    break;
                }
                current = current.Next;
            }
        }

        public void InsertinSorted(Author data)
        {
            NodeAuthor n = new NodeAuthor(data,null);
            if (head == null) { head = n; }
            else
            {
                if (head.Data <= data) 
                {
                    n.Next = head;
                    head = n;
                }
                else
                {
                    NodeAuthor s = head;
                    while (s!=null && s.Next != null && s.Next.Data >= data)
                    {
                        s=s.Next;
                    }
                    n.Next = s.Next;
                    s.Next = n;
                }
            }
        }
    }


    class Program
    {
        const string CFd = "Authors.txt";
        const string CFr = "Results.txt";

        static void Main(string[] args)
        {
            // TODO (1): Add required commands
            // All results are presented to CONSOLE
            // Create container A
            if (File.Exists(CFr))
                File.Delete(CFr);
            LinkedListOfAuthors A = new LinkedListOfAuthors();
            Read(CFd, A);
            Print("Container A: initial data", A);
            // Display name and number of books published by first most popular author
            int bookCount;
            string mostPopular = A.MostPopular(out bookCount);
            Console.WriteLine(mostPopular);
            Console.WriteLine(bookCount);
            // Enter filter criteria p from keyboard
            string p = Console.ReadLine();
            // Create container B
            LinkedListOfAuthors B = new LinkedListOfAuthors();
            Create(A, B, p);
            Print(CFr, B);
            // Sort elements in container B
            B.SelectionSort();
            Print(CFr, B);
            // Find last female author in container B and insert data of first element after such author
            Author lastFemale = Find(B, Gender.Female);
            if (lastFemale != null)
            {
                Console.WriteLine("Last female author is: " + lastFemale);
            }
            else
            {
                Console.WriteLine("No female author found.");
            }
            B.Insert(lastFemale, B.First());
            Print(CFr, B);
            // Display number of element in container B

        }

        // Reads initial data from file fv to container A by creating a direct singly linked list
        // METHOD IS ALREADY IMPLEMENTED
        static void Read(string fv, LinkedListOfAuthors A)
        {
            using (var file = new StreamReader(fv))
            {
                string mLine;
                while ((mLine = file.ReadLine()) != null)
                {
                    string[] parts = mLine.Split(';'); // line fragments (parts)
                    string authorName = parts[0].Trim();
                    string bookName = parts[1].Trim();
                    Gender gender;
                    Enum.TryParse(parts[2], out gender);
                    string pHouse = parts[3].Trim();
                    double Price = Convert.ToDouble(parts[4]);
                    Author author = new Author(authorName, bookName, gender, pHouse, Price);
                    A.AddToEnd(author);
                }
            }
        }

        // TODO (1): implement method by given header
        // Prints elements of container A to console using table format; 
        // header – label (note) above the table
        // Method is implemented in class Program
        static void Print(string header, LinkedListOfAuthors A)
        {
            using (StreamWriter writer = new StreamWriter("Results.txt", true))
            {
                writer.WriteLine("\n");
                header = string.Format("{0, -20} {1, 8}  {2, -8} {3, -10} {4, 6:f2}", "Name", "Book", "Gender", "Publisher", "Price");
                writer.WriteLine("----------------------------------------------");
                writer.WriteLine(header);
                writer.WriteLine("----------------------------------------------");
                for (A.Start(); A.Exists(); A.Next())
                {
                    Author a = A.GetData();
                    writer.WriteLine(a.ToString());
                }
                writer.WriteLine("----------------------------------------------");
            }
        }


        // TODO (1): implement method by given header
        // Creates a new container B (reverse linked list, deep copy) of authors of specified publishing house p 
        // Uppercase and lowercase letters in filter p are treated as the same (case-insensitive search)
        // Method is implemented in class Program
        static void Create(LinkedListOfAuthors A, LinkedListOfAuthors B, string p)
        {
            for (A.Start(); A.Exists(); A.Next())
            {
                Author temp = A.GetData();
                //if(temp.publishingHouse == p)
                if (string.Equals(temp.publishingHouse, p, StringComparison.OrdinalIgnoreCase))
                {
                    Author temp1 = new Author(temp.authorName, temp.bookName, temp.Gender, temp.publishingHouse, temp.Price);
                    B.AddToEnd(temp1);
                }
            }
        }


        // TODO (1): implement method by given header
        // Finds and returns last author (null if not found) for specified gender
        // Method is implemented in class Program
        static Author Find(LinkedListOfAuthors B, Gender gender)
        {
            // TODO: implement method
            Author author = new Author();
            for (B.Start(); B.Exists(); B.Next())
            {
                Author temp = B.GetData();
                if (temp.Gender == gender)
                {
                    author = temp;
                }
            }
            return author;
            //throw new NotImplementedException();
        }

    }
}

