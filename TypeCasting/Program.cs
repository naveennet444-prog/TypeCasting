using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypeCasting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Type casting: Converting one data type to another data type.
            //Syntax: Convert.ToDataType();
            //Ex: double to int

            //here we are converting double to integer
            double d = 101.222;
            int i;//here declaring the int variable
            i = Convert.ToInt32(d);//Here we are assigng the data to int varaiable i.

            //Here i am converting integer to double
            int aa = 100;
            double dd = Convert.ToDouble(aa);

            //here i am converting double to string
            string result = Convert.ToString(d);

            //here i am convertin string to double
            double doubleconversion = Convert.ToDouble(result);
            Console.WriteLine("the value of d is :" + doubleconversion);


            Console.WriteLine("the value of d is :" + d);
            Console.WriteLine(" the value of i is :" + i);
            Console.WriteLine("the value of result  is:" + result);
            Console.WriteLine("The value of dd is:" + dd);
            Console.ReadLine();
        }
    }
}
