using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Student Utility Center

            Console.WriteLine("-------------------------------");
            Console.WriteLine("=====student utility center====".ToUpper());
            Console.WriteLine("-------------------------------\n");

            Console.WriteLine("1. Grade Evaluator.");
            Console.WriteLine("2. Simple Calculator.");
            Console.WriteLine("3. Season Selector.");
            Console.WriteLine("4. User Role Checker.");
            Console.WriteLine("5. Exit.");

            Console.WriteLine("Choose an option: \n");
            int option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:
                    Console.WriteLine("Enter a grade by letter: ");
                    char grade = Convert.ToChar(Console.ReadLine());

                    switch (grade)
                    {
                        case 'A':
                            Console.WriteLine("Excellent");
                            break;

                        case 'B':
                            Console.WriteLine("Very Good");
                            break;

                        case 'C':
                            Console.WriteLine("Good");
                            break;

                        case 'D':
                            Console.WriteLine("Average");
                            break;

                        case 'F':
                            Console.WriteLine("Failed");
                            break;

                        default:
                            Console.WriteLine("Invalid grade!");
                            break;
                    }
                    break;

                case 2:
                    Console.WriteLine("Enter a number: ");
                    double num1 = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Enter a second number:");
                    double num2 = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Enter a mathematical operator (+, -, *, /)");
                    char Operation = Convert.ToChar(Console.ReadLine());

                    switch (Operation)
                    {
                        case '+':
                            Console.WriteLine($"Result: {num1 + num2}");
                            break;

                        case '-':
                            Console.WriteLine($"Result: {num1 - num2}");
                            break;

                        case '*':
                            Console.WriteLine($"Result: {num1 * num2}");
                            break;

                        case '/':
                            if(num2 != 0)
                            {
                                Console.WriteLine($"Result: {num1 / num2}");
                            }
                            else
                            {
                                Console.WriteLine("Cannot divide by zero!");
                            }
                            break;

                        default:
                            Console.WriteLine("Invalid mathematical operator! ");
                            break;
                    }
                    break;

                case 3:
                    Console.WriteLine("Enter a number for month (1-12)");
                    int month = Convert.ToInt32(Console.ReadLine());

                    switch (month)
                    {
                        case 12:
                        case 1:
                        case 2:
                            Console.WriteLine("Winter");
                            break;

                        case 3:
                        case 4:
                        case 5:
                            Console.WriteLine("Spring");
                            break;

                        case 6:
                        case 7:
                        case 8:
                            Console.WriteLine("Summer");
                            break;

                        case 9:
                        case 10:
                        case 11:
                            Console.WriteLine("Autumn");
                            break;

                        default:
                            Console.WriteLine("Invalid month!");
                            break;
                    }
                    break;

                case 4:
                    Console.WriteLine("Enter a user role: ");
                    string role = Convert.ToString(Console.ReadLine());

                    switch (role){
                        case "Admin":
                            Console.WriteLine("Administrator access");
                            break;

                        case "Student":
                            Console.WriteLine("Student access");
                            break;

                        case "Teacher":
                            Console.WriteLine("Teacher access");
                            break;

                        case "Guest":
                            Console.WriteLine("Limited access");
                            break;

                        default:
                            Console.WriteLine("Unknown role!");
                            break;
                    }
                    break;

                case 5:
                    Console.WriteLine("Thank you for using Student Utility Center!");
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }
        }
    }
}
