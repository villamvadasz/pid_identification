using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace kyrk.parameter
{
    public class erwinsamal
    {
        public PID_Parameters erwinSamalcalculate_P(HPT1_Parameters hpt1_parameters)
        {            
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            result.Ap = (Math.PI / 4.0) * (piwinger.convertToTf(hpt1_parameters.T1) / (hpt1_parameters.Th * hpt1_parameters.Ap));
            return result;
        }
        public PID_Parameters erwinSamalcalculate_PI(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            result.Ap = (Math.PI / 4.0) * (piwinger.convertToTf(hpt1_parameters.T1) / (hpt1_parameters.Th * hpt1_parameters.Ap));
            result.Ti = 3.3 * hpt1_parameters.Th;
            return result;
        }
        public PID_Parameters erwinSamalcalculate_PID(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            result.Ap = (Math.PI / 4.0) * (piwinger.convertToTf(hpt1_parameters.T1) / (hpt1_parameters.Th * hpt1_parameters.Ap));
            result.Ti = 2.0 * hpt1_parameters.Th;
            result.Td = 0.5 * hpt1_parameters.Th;
            return result;
        }
    }
}
