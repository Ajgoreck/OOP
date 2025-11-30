using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_ComplexGUI
{
    internal class Grade
    {
        public int EvalGrade { get; set; }     // grade (number: 1..10) 
        public string GradeW { get; set; }     // word explanation of grade 

        /// <summary> 
        /// Constructor with parameters 
        /// </summary> 
        /// <param name="EvalGrade">New value of evaluation</param> 
        /// <param name="GradeW">New value of word explanation of grade</param> 
        public Grade(int EvalGrade, string GradeW)
        {
            this.EvalGrade = EvalGrade;
            this.GradeW = GradeW;
        }

        /// <summary> 
        /// Print method for single grade in knowledge evaluation system 
        /// </summary> 
        /// <returns>Concatenated string: grade, word explanation </returns> 
        public override string ToString()
        {
            string line;
            line = string.Format("{0, 4} {1, -12}", EvalGrade, GradeW);
            return line;
        }
    }
}
