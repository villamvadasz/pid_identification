using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace kyrk.parameter
{
    public class cohencoon
    {

        private const double LN2 = 0.69314718055994530941723212145818;
        private double cohencoon_Kc = 0.0;
        private double cohencoon_Ti = 0.0;
        private double cohencoon_Td = 0.0;

        public PID_Parameters cohencoon_calculate_PID(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            cohencoon_calculation_pid(hpt1_parameters.Ap, hpt1_parameters.Th / hpt1_parameters.T1, hpt1_parameters.Th);
            result.Ap = cohencoon_Kc;
            result.Ti = cohencoon_Ti;
            result.Td = cohencoon_Td; 
            return result;
        }
        public PID_Parameters cohencoon_calculate_PI(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            cohencoon_calculation_pi(hpt1_parameters.Ap, hpt1_parameters.Th / hpt1_parameters.T1, hpt1_parameters.Th);
            result.Ap = cohencoon_Kc;
            result.Ti = cohencoon_Ti;
            return result;
        }
        public PID_Parameters cohencoon_calculate_P(HPT1_Parameters hpt1_parameters)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            cohencoon_calculation_p(hpt1_parameters.Ap, hpt1_parameters.Th / hpt1_parameters.T1);
            result.Ap = cohencoon_Kc;
            return result;
        }
        private void cohencoon_calculation_p(double K, double r)
        {
            cohencoon_Kc = (1.0 / (K * r)) * (1.0 + (r / 3.0));
        }
        private void cohencoon_calculation_pi(double K, double r, double tdel)
        {
            cohencoon_Kc = (1.0 / (K * r)) * (0.9 + (r / 12.0));
            cohencoon_Ti = tdel * ((30.0 + (3.0 * r)) / (9.0 + (20.0 * r)));
        }
        private void cohencoon_calculation_pid(double K, double r, double tdel)
        {
            cohencoon_Kc = (1.0 / (K * r)) * ((4.0 / 3.0) + (r / 4.0));
            cohencoon_Ti = tdel * ((32.0 + (6.0 * r)) / (13.0 + (8.0 * r)));
            cohencoon_Td = tdel * (4.0 / (11.0 + (2.0 * r)));
        }
    }
}
