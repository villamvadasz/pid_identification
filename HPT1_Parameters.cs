using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace kyrk.parameter
{
    public class HPT1_Parameters
    {
        public double Ap = 0.0f;
        public double Th = 0.0f;
        public double T1 = 0.0f;

        public HPT1_Parameters(double Ap, double Th, double T1)
        {
            this.Ap = Ap;
            this.Th = Th;
            this.T1 = T1;
        }
        public void Print()
        {
            Console.Out.WriteLine("Ap="+this.Ap.ToString().Replace(',', '.')+" Th="+this.Th.ToString().Replace(',', '.')+"s Ti=" + this.T1.ToString().Replace(',', '.')+ "s");
        }
        public void SaveCSV(string filename)
        {
            TextWriter tw = new StreamWriter(filename);
            tw.WriteLine("Ap, Th, Ti");
            tw.WriteLine(this.Ap.ToString().Replace(',', '.') + ", " + this.Th.ToString().Replace(',', '.') + ", " + this.T1.ToString().Replace(',', '.'));
            tw.Close();
        }
        public void SaveXML(string filename)
        {
        }
    }
}
