namespace Exercise1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter numbers separated by spaces (e.g., 1 2 3):");
            string input = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("No input provided.");
                return;
            }

            string[] inputParts = input.Split(' ');
            int[] numbers = new int[inputParts.Length];

            for (int i = 0; i < inputParts.Length; i++)
            {
                // This is the specific error handling for Task 2
                if (!int.TryParse(inputParts[i], out int result))
                {
                    Console.WriteLine($"Error: '{inputParts[i]}' is not a valid integer.");
                    return; 
                }
                numbers[i] = result;
            }

            Console.WriteLine($"Successfully read {numbers.Length} numbers.");
        }
    }
}