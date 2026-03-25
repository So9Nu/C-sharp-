// namespace ClassAndObject;
//
// public class Guessing
// {
//     public static void Main(string[] args)
//     {
//         string choice; 
//
//         do
//         {
//             Console.WriteLine("\nGuess a Number Between 0 to 100:");
//             Random randomGenerator = new Random();
//             int targetNumber = randomGenerator.Next(0, 101);
//
//             
//             string input = Console.ReadLine();
//             int userGuess;
//             
//             
//             if (int.TryParse(input, out userGuess))
//             {
//                 if (userGuess == targetNumber)
//                 {
//                     Console.WriteLine("Congratulations! You Guessed The Number");
//                 }
//                 else 
//                 {
//                     Console.WriteLine($"Wrong! The actual number was: {targetNumber}");
//                 }
//             }
//
//            
//             Console.WriteLine("Do you want to continue? (y/n):");
//             choice = Console.ReadLine().ToLower(); 
//
//         } while (choice == "y"); 
//         
//         Console.WriteLine("Thanks for playing!");
//     }
// }