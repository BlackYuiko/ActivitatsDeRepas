namespace RepasoExamen
{
    public class Program
    {
        const string IncorrectNumber = "Error, you didn't put a correct number.";
        public static void Main()
        {
            const string AskNumber = "Choose the number of the weekend day: ";

            Console.Write(AskNumber);
            bool validNumber = Int32.TryParse(Console.ReadLine(), out int number);

            if (validNumber)
            {
                Console.WriteLine(GetWeekDay(number));
            } else
            {
                Console.WriteLine(IncorrectNumber);
            }
            
        }
        public static string GetWeekDay(int dayNumber) 
        {
            if (dayNumber > 0 && dayNumber <= 7)
            {
                if (dayNumber == 1) return "Monday";
                if (dayNumber == 2) return "Tuesday";
                if (dayNumber == 3) return "Wednesday";
                if (dayNumber == 4) return "Thursday";
                if (dayNumber == 5) return "Friday";
                if (dayNumber == 6) return "Saturday";
                if (dayNumber == 7) return "Sunday";
            }
            else
            {
                return IncorrectNumber;
            }

            return IncorrectNumber;
        }
    }
}