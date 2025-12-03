using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace kyrk.parameter
{
    public class ZieglerNichols
    {
        public PID_Parameters calculateZieglerNichols_P(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            result.Ap = (1.0 / hpt1_parameters.Ap) * (ratioT1Th);
            return result;
        }
        public PID_Parameters calculateZieglerNichols_PI(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            result.Ap = (0.9 / hpt1_parameters.Ap) * (ratioT1Th);
            result.Ti = 3.3 * hpt1_parameters.Th;
            return result;
        }
        public PID_Parameters calculateZieglerNichols_PID(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            result.Ap = (0.9 / hpt1_parameters.Ap) * (ratioT1Th);
            result.Ti = 2.0 * hpt1_parameters.Th;
            result.Td = 0.5 * hpt1_parameters.Th;
            return result;
        }
    }
}
