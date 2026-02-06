/// <summary>
/// Write a program and ask the user to enter 5 numbers. If a number has been previously entered, display 
/// an error message and ask the user to re-try. Once the user successfully enters 5 unique numbers, sort them 
/// and display the result on the console.
/// </summary>


using System;
using System.ComponentModel.Design;

namespace C_sharp_course_Arrays_and_lists_ex
{
    class Program
    {
        static void Main(string[] args)
        {


            var numbers = new List<int>();
            while (numbers.Count < 5)
            {

                Console.Write("Write a number:");
                var number = Convert.ToInt32(Console.ReadLine());

                if (numbers.Contains(number))
                {
                    Console.WriteLine("You've just entered this number!");
                    continue;
                }
                else
                {

                    numbers.Add(number);
                }
            }

        numbers.Sort();
        foreach(var num in numbers)
            {
                Console.WriteLine("You entered unique 5 numbers:  " + num);
            }
       

            
        }
    }
}