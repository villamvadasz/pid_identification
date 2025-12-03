using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace kyrk.parameter
{
    public class chr
    {
        //Chien-Hrones-Reswick
        public PID_Parameters chr_calculate_step_PID(HPT1_Parameters hpt1_parameters, bool swing)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            if (swing)
            {
                result.Ap = (1.20 / hpt1_parameters.Ap) * (ratioT1Th);
                result.Ti = 2.0 * hpt1_parameters.Th;
                result.Td = 0.42 * hpt1_parameters.Th;
            }
            else
            {
                result.Ap = (0.95 / hpt1_parameters.Ap) * (ratioT1Th);
                result.Ti = 2.4 * hpt1_parameters.Th;
                result.Td = 0.42 * hpt1_parameters.Th;
            }
            return result;
        }
        public PID_Parameters chr_calculate_step_PI(HPT1_Parameters hpt1_parameters, bool swing)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            if (swing)
            {
                result.Ap = (0.70 / hpt1_parameters.Ap) * (ratioT1Th);
                result.Ti = 2.3 * hpt1_parameters.Th;
            }
            else
            {
                result.Ap = (0.6 / hpt1_parameters.Ap) * (ratioT1Th);
                result.Ti = 4.0 * hpt1_parameters.Th;
            }
            return result;
        }
        public PID_Parameters chr_calculate_step_P(HPT1_Parameters hpt1_parameters, bool swing)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            if (swing)
            {
                result.Ap = (0.70 / hpt1_parameters.Ap) * (ratioT1Th);
            }
            else
            {
                result.Ap = (0.3 / hpt1_parameters.Ap) * (ratioT1Th);
            }
            return result;
        }
        public PID_Parameters chr_calculate_speed_PID(HPT1_Parameters hpt1_parameters, bool swing)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            if (swing)
            {
                result.Ap = (0.95 / hpt1_parameters.Ap) * (ratioT1Th);
                result.Ti = 1.35 * hpt1_parameters.T1;
                result.Td = 0.47 * hpt1_parameters.Th;
            }
            else
            {
                result.Ap = (0.6 / hpt1_parameters.Ap) * (ratioT1Th);
                result.Ti = 1.0 * hpt1_parameters.T1;
                result.Td = 0.5 * hpt1_parameters.Th;
            }
            return result;
        }
        public PID_Parameters chr_calculate_speed_PI(HPT1_Parameters hpt1_parameters, bool swing)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            if (swing)
            {
                result.Ap = (0.60 / hpt1_parameters.Ap) * (ratioT1Th);
                result.Ti = 1.0 * hpt1_parameters.T1;
            }
            else
            {
                result.Ap = (0.35 / hpt1_parameters.Ap) * (ratioT1Th);
                result.Ti = 1.2 * hpt1_parameters.Th;
            }
            return result;
        }
        public PID_Parameters chr_calculate_speed_P(HPT1_Parameters hpt1_parameters, bool swing)
        {
            PID_Parameters result = new PID_Parameters(0.0f, 0.0f, 0.0f);
            double ratioT1Th = hpt1_parameters.T1 / hpt1_parameters.Th;
            if (swing)
            {
                result.Ap = (0.70 / hpt1_parameters.Ap) * (ratioT1Th);
            }
            else
            {
                result.Ap = (0.3 / hpt1_parameters.Ap) * (ratioT1Th);
            }
            return result;
        }
    }
}
