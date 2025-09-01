using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1

            //Console.WriteLine("Please enter any num : ");
            //int num = int.Parse(Console.ReadLine());
            //Console.WriteLine("You entered: " + num);

            //    //2

            //    string input = "123abc";
            //    int result = Convert.ToInt32(input); // Unhandled exception. System.FormatException: The input string '123abc' was not in a correct format.
            //    Console.WriteLine("Converted number: " + result);


            bool isParsed = int.TryParse("123abc", out int result);

            if (isParsed)
            {
                Console.WriteLine("Parsed successfully: " + result);
            }
            else
            {
                Console.WriteLine("Failed to parse input.");
            }


            //    //3

            //    float num1 = 2.3f;
            //    float num2 = 2.5f;

            //float sum = num1 + num2; //the res is 4.8
            //float product = num1 * num2; //the res is 5.75

            //    Console.WriteLine("sum");
            //    Console.WriteLine("product");

            //4


            //int x = 5;
            //int y = x;
            //y = 10;

            //Console.WriteLine(x); // x=5
            //Console.WriteLine(y); // y=10


            //5

            //int[] arr1 = { 1, 2, 3 };
            //int[] arr2 = arr1; //{ 1, 2, 3 };

            //arr2[0] = 0;

            //Console.WriteLine(arr1[0]); //{0}
            //Console.WriteLine(arr2[0]); //{0}


            //6 

            //string x =(Console.ReadLine());
            //string y =(Console.ReadLine());
            //string full = (x + "" + y);
            //Console.WriteLine(full);

            //7
            //b)A value 1 will be assigned to d.

            //8
            //6 1

            //9
            //7 7

            //10



        }
    }
}
