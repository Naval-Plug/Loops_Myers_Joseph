namespace Loops_Myers_Joseph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Asks for sigmaness and and stores as reply and reply2
            Console.WriteLine("Why is Joesph Myers a Skibidi Sigma?");
            string reply = Console.ReadLine();
            Console.WriteLine($"The sentence, \"{reply}\" has {CountNumberOfSpaces(reply)} spaces");

            Console.WriteLine("Please enter a whole number");
            string reply2 = Console.ReadLine();
            Console.WriteLine($"The sum of the individual digis of {reply}is {SumOfDigits(reply2)}!!!!!!!!!");
        }
        // Check space number and its sum
        static int CountNumberOfSpaces(string sentence)
        {
            int numberOfSpaces = 0;
            foreach (char character in sentence)
            {
                if (character == ' ')
                
                    numberOfSpaces++;
                
            }
            return numberOfSpaces;
        }
        static int SumOfDigits(string number)
        {
            int sum = 0;
            foreach (char digit in number)
            {
                sum += (int)Char.GetNumericValue(digit);
            }

            return sum;
        }
    }
}
