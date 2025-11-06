using System;

namespace Example
{
    internal class CheckInputData
    {


        public static int ConvertDataToInt(string num, out string message)
        {
            try
            {
                message = null;
                return int.Parse(num);
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return 0;
            }
        }

        public static double ConvertDataToDouble(string num, out string message)
        {
            try
            {
                message = null;
                return double.Parse(num);
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return 0;
            }
        }
    }
}
