using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace kyrk.parameter
{
    public class PID_Parameters
    {
        public double Ap = 0.0f;
        public double Ti = 0.0f;
        public double Td = 0.0f;
        public double SamplingTime = 0.0f;
        public double SPWM_Period = 0.0f;

        public PID_Parameters(double Ap, double Ti, double Td)
        {
            this.Ap = Ap;
            this.Ti = Ti;
            this.Td = Td;
        }

        public PID_Parameters(double Ap, double Ti, double Td, double SamplingTime)
        {
            this.Ap = Ap;
            this.Ti = Ti;
            this.Td = Td;
            this.SamplingTime = SamplingTime;
        }
        public PID_Parameters(double Ap, double Ti, double Td, double SamplingTime, double SPWM_Period)
        {
            this.Ap = Ap;
            this.Ti = Ti;
            this.Td = Td;
            this.SamplingTime = SamplingTime;
            this.SPWM_Period = SPWM_Period;
        }
        public void Print()
        {
            Console.Out.WriteLine("Ap=" + this.Ap.ToString().Replace(',', '.') + " Ti=" + this.Ti.ToString().Replace(',', '.') + "s Td=" + this.Td.ToString().Replace(',', '.') + "s");
        }
    }
}
