using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace kyrk.parameter
{
    public class piwinger
    {
        public PID_Types piwingerCalculation(double Tf, double Th)
        {
            PID_Types result = PID_Types.Controller_Type_P; ;
            double ratio = piwingerCalculationG(Tf, Th);
            if (ratio >= 100.0)
            {
                result = PID_Types.Controller_Type_P;
            }
            else if ((ratio >= 7.4) && (ratio < 100.0))
            {
                result = PID_Types.Controller_Type_PI;
            }
            else if ((ratio >= 3.3) && (ratio < 7.4))
            {
                result = PID_Types.Controller_Type_PID;
            }
            else if ((ratio >= 1.8) && (ratio < 3.3))
            {
                result = PID_Types.Controller_Type_Cascade;
            }
            else if (ratio < 1.8)
            {
                result = PID_Types.Controller_Type_I;
            }
            return result;
        }

        private double piwingerCalculationG(double Tf, double Th)
        {
            return (Tf / Th);
        }

        static public double convertToT1(double Tf)
        {
            return Tf / 2.1972245773362193827904904738451; //ln9
        }

        static public double convertToTf(double T1)
        {
            return T1 * 2.1972245773362193827904904738451;//ln9
        }

    }
}
