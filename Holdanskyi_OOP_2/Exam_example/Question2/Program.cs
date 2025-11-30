//---------------------------------------------------------------
//                 P175B123 for English students
//                 Exam sample task. Question2
//---------------------------------------------------------------

using System;

namespace Question2
{

    /// <summary>
    /// Stores data about single candidate
    /// Abstract base class (inherits from Object)
    /// </summary>
    abstract class Candidate : Object
    {
        protected const double BS = 800.00;                 // Value of basic salary
        // Auto-properties
        protected string nameSurname { get; set; }          // Surname and name of candidate
        protected int Age { get; set; }                     // Age
        protected double workExperience { get; set; }       // Work experience in years

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="nameSurname">New value of name and surname (default is empty)</param>
        /// <param name="Age">New value of agee (default is 0)</param>
        /// <param name="workExperience">New value of work experience (default is 0)</param>
        public Candidate(string nameSurname = "", int Age = 0, double workExperience = 0.0)
        {
            this.nameSurname = nameSurname;
            this.Age = Age;
            this.workExperience = workExperience;
        }

        // TODO: uncomment abstract method
        public abstract double CalculateSalary();


        // TODO: Implement method by the given header
        // Method for creating a string output from class properties 
        public override string ToString()
        {
            // TODO: method return value must be properly re-evaluated
            return String.Format(" {0,-12} {1,-12} {2,-12}",
                nameSurname, Age, workExperience);
        }
    }

    /// <summary>
    /// Stores data about single candidate
    /// Derived class (inherits from Candidate)
    /// </summary>
    class Programmer : Candidate
    {
        // TODO: design class properties
        public double Experience { get; set; }
        public int Complaints { get; set; }
        // TODO: implement constructor
        public Programmer() : base() { }
        public Programmer(string nameSurname, int Age, double workExperience, double experience, int complaints) : base(nameSurname, Age, workExperience)
        {
            this.Experience = experience;
            this.Complaints = complaints;
        }
        // TODO: override method CalculateSalary()
        // TODO: uncomment method 
        public override double CalculateSalary()
        {
            // TODO: method return value must be properly re-evaluated
            return BS + 0.2*BS*1.1*Experience + 0.1*BS*(-1)*Complaints;
        }

        // TODO: Implement method by the given header
        // Method for creating a string output from all  roperties 
        public override string ToString()
        {
            return String.Format("{0,-12} {1,-12} {2,-10}", base.ToString(), Experience, Complaints);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Fill C(n) array with values

            // TODO: uncomment code
            int cn = 3; 
            Candidate[] C = new Candidate[cn];
            C[0] = new Programmer("Programmer1", 29, 1.1, 1.5, 0);
            C[1] = new Programmer("Programmer2", 39, 11.5, 2.2, 3);
            C[2] = new Programmer("Programmer3", 30, 3.0, 3.6, 0);
            //Console.WriteLine(C[0].ToString());
            //TODO: call method to print initial data with salaries of programmers
            Print("Initial data", C, cn);
        }

        // TODO: implement method by given header
        // Prints initial data (stored in C(cn)) with salaries (SFP) in table format
        // note  - label above table
        public static void Print(string note, Candidate[] C, int cn)
        {
            Console.WriteLine(note);
            for (int i = 0;  i < cn; i++)
            {
                Candidate c = C[i];
                Console.WriteLine(c.ToString() + c.CalculateSalary());

            }
        }

    }
}
