using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace CWExample
{
    internal class PL
    {
        private string name;
        private int P1;
        private int P2;
        private int P3;

        public PL(string name, int p1, int p2, int p3)
        {
            this.name = name;
            P1 = p1;
            P2 = p2;
            P3 = p3;
        }

        public string GetName() { return name; }
        public int GetP1() { return P1; }
        public int GetP2() { return P2; }
        public int GetP3() { return P3; }
    }


    internal class Program
    {
        const string CFd = "ProgrammingLanguages.txt";
        const string CFr = "Results.txt";
        const int CMax = 100;
        static void Main(string[] args)
        {
            if (File.Exists(CFr))
                File.Delete(CFr);
            PL[] PLS = new PL[CMax];
            int n = 0;
            Read(CFd, PLS, ref n);
            string note = "Initial data:";
            Print(CFr, note, PLS, n);
            int position = 0;
            position = FindPrizeWinner(PLS, n, position);
            int k = 1;
            note = "Prize winner:";
            PL pl = PLS[position];
            PL[] pl1 = new PL[CMax];
            pl1[0] = pl;
            Print(CFr, note, pl1, k);
            PL[] NewC = new PL[CMax];
            int newn = 0;
            PL Last = PLS[n - 1];
            note = "New collection (results)";
            CreateCollection(PLS, n, NewC, ref newn, Last);
            Print(CFr, note, NewC, newn);
        }

        static void Read(string CFd, PL[] PLS, ref int n)
        {
            using(StreamReader reader = new StreamReader(CFd))
            {
                string line = reader.ReadLine();
                n = int.Parse(line);
                string[] parts;
                for (int i=0; i<n; i++)
                {
                    line = reader.ReadLine();
                    parts = line.Split(';');
                    string name = parts[0];
                    int P1 = int.Parse(parts[1]);
                    int P2 = int.Parse(parts[2]);
                    int P3 = int.Parse(parts[3]);
                    PLS[i] = new PL(name, P1, P2, P3);
                }
            }
        }

        static void Print(string CFr, string note, PL[] PLS, int n)
        {
            using(StreamWriter writer = new StreamWriter(CFr,true))
            {
                writer.WriteLine(note);
                writer.WriteLine("----------------------------------");
                writer.WriteLine("{0,5} | {1} | {2} | {3}", "Name", "P1", "P2", "P3");
                writer.WriteLine("----------------------------------");
                for(int i=0; i<n;i++)
                {
                    PL pl = PLS[i];
                    writer.WriteLine("{0,5} | {1} | {2} | {3}", pl.GetName(), pl.GetP1(), pl.GetP2(), pl.GetP3());
                }

            }
        }

        static int FindPrizeWinner(PL[] PLS, int n, int position)
        {
            for (int i=0; i<n; i++)
            {
                PL pl = PLS[i];
                if (pl.GetP1()<4 && pl.GetP2()<4 && pl.GetP3()<4)
                {
                    position = i;
                }
            }
            return position;
        }

        static void CreateCollection(PL[] PLS, int n, PL[] NewC, ref int newn, PL Last)
        {
            for(int i=0; i<n; i++) 
            {
                PL pl = PLS[i];
                if(pl.GetP1() < Last.GetP1())
                {
                    NewC[newn] = pl;
                    newn++;
                }
            }
        }
    }
}
