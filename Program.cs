namespace RepasoExamen
{
    public class Program
    {
        public static void Main()
        {
            const int UserNumbers = 10;
            const string AskNumber = "Put the {0} number: ";
            const string IncorrectNumber = "Error! You lost 1 try.";
            const string MsgListOrder = "\nList ordered: ";
            const string EvenNumbers = "\nYou have {0} even numbers.";
            const string OddNumbers = "You have {0} odd numbers.";

            int evenCounter = 0;
            int oddCounter = 0;
            string? inputUser;


            int[] arrayNumbers = new int[UserNumbers];

            for (int i = 0; i < UserNumbers; i++)
            {
                Console.Write(AskNumber, i + 1);
                inputUser = Console.ReadLine();
                if (Int32.TryParse(inputUser, out int number)) 
                {
                    arrayNumbers[i] = number;
                    if (number % 2 == 0)
                    {
                        evenCounter++;
                    }
                    else
                    {
                        oddCounter++;
                    }
                }
                else
                {
                    Console.WriteLine(IncorrectNumber);
                }
            }
            for (int i = 0; i < arrayNumbers.Length; i++) //Bubble Sort
            {
                for (int j = 0; j < arrayNumbers.Length - 1; j++)
                {
                    if (arrayNumbers[j] > arrayNumbers[j+1])
                    {
                        int aux = arrayNumbers[j + 1];
                        arrayNumbers[j+1] = arrayNumbers[j];
                        arrayNumbers[j] = aux;
                    } 
                }
            }
            Console.Write(MsgListOrder);
            for (int i = 0; i < arrayNumbers.Length; i++)
            {
                Console.Write($"{arrayNumbers[i]} ");
            }
            Console.WriteLine(EvenNumbers,evenCounter);
            Console.WriteLine(OddNumbers, oddCounter);
        }
    }
}


