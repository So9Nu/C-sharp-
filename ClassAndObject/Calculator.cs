// using System.ComponentModel;
// using System.Security.Cryptography.X509Certificates;
//
// namespace ClassAndObject;
//
// public class Calculator
// {
//     public static void Main(string[] args)
//     {
//         Console.WriteLine("Enter a Fist Number");
//         int a = int.Parse(Console.ReadLine());
//         Console.WriteLine("Enter a Second Number");
//         int b = int.Parse(Console.ReadLine());
//
//         Console.WriteLine("Enter operator(+,-,*,/):");
//         char op = Console.ReadLine()[0];
//
//         if (op == '+')
//         {
//             Console.WriteLine("Result = " + (a+b));
//         }
//         else if (op == '-')
//         {
//             Console.WriteLine("Result = "+(a-b));
//         }
//         else if (op == '*')
//         {
//             Console.WriteLine("Result = " + (a * b));
//         }
//         else if (op == '/')
//         {
//             Console.WriteLine("Result = " + (a/b));
//             
//         }
//         else
//         {
//             Console.WriteLine("Invalid operator");
//         }
//
//         Console.WriteLine("do you want to continue ? (y/n):");
//         char choice = Console.ReadLine()[0];
//         
//             if (choice == 'n' || choice == 'N');
//             
//     }
// }