namespace Assignment_5._4._1
{
    internal class Program
    {
        //Displays the individual digits of a given number using recursion
        //Status: Complete
        static void Main(string[] args)
        {
            PrintOutput(1234);
            PrintOutput(93837463);
            PrintOutput(GetUserNumber());
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void GetDigit(uint number)
        {
            if (number > 0)
            {
                GetDigit(number / 10);
                Console.Write(number % 10 + " ");
            }            
        }
        static void PrintOutput(uint number)
        {
            Console.Write($"The digits in the number {number} are: ");
            GetDigit(number);
            Console.WriteLine();
        }
        static uint GetUserNumber()
        {
            uint userInput = 0;
            Console.Write("Enter any number: ");
            while (!UInt32.TryParse(Console.ReadLine(), out userInput))
            {
                Console.Write("Invalid entry, please enter a positive integer: ");
            }
            return userInput;
        }
    }
}
