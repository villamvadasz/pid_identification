using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace kyrk.parameter
{
    public class Rosenberg
    {
        public PID_Parameters Rosenberg_calculate_P(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            result.Ap = (1.0 / hpt1_parameters.Ap) * (ratioT1Th);
            return result;
        }
        public PID_Parameters Rosenberg_calculate_PI(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            result.Ap = (0.91 * hpt1_parameters.Ap) * (ratioT1Th);
            result.Td = 3.3 * hpt1_parameters.Th;
            return result;
        }
        public PID_Parameters Rosenberg_calculate_PID(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            result.Ap = (1.2 * hpt1_parameters.Ap) * (ratioT1Th);
            result.Ti = 2.0 * hpt1_parameters.Th;
            result.Td = 0.44 * hpt1_parameters.Th;
            return result;
        }
    }
}
