namespace ClassObjectMethods
{
    public class Calculator
    {
        // Method with no return value
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method that returns an integer
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method with an optional parameter
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}