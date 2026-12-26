
using ClassLibrary1;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.IO;
namespace RandomGenerator
{
    [Flags]
    enum BufferOptions
    {
        None = 0,
        Uppercase = 1,
        Lowercase = 2,
        Digits = 4,
        SpecialCharacters = 8
    }

    internal class Program
    {
        const string UppercaseBuffer = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string LowercaseBuffer = "abcdefghijklmnopqrstuvwxyz";
        const string DigitsBuffer = "0123456789";
        const string SpecialCharactersBuffer = "!@#$%^&*()-+";

        static void Main(string[] args)
        {


            while (true)
            {
                Console.WriteLine("Please select an option:");
                Console.WriteLine("[1] Generate random number   [2] Generate random string   [0] Exit");
                int option = int.TryParse(Console.ReadLine(), out int result) ? result : -1;

                switch (option)
                {
                    case 1:
                        GenerateRandomNumber();
                        break;
                    case 2:
                        GenerateRandomString();
                        break;
                    case 0:
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please choose 0, 1 or 2.");
                        break;
                }

                Console.WriteLine("############################");
            }

            //----------Random number----------


        }

        static void GenerateRandomNumber()

        {
            int min, max;

            while (true)
            {
                min = ReadInt("Enter the minimum value: ");
                max = ReadInt("Enter the maximum value: ");

                if (min < max) break;

                Console.WriteLine("Invalid range. Minimum value must be less than maximum value.");
            }

            // max + 1 عشان الحد الأعلى يبقى داخل في النتيجة
            int value = Random.Shared.Next(min, max + 1);
            Console.WriteLine($"Random number between {min} and {max}: {value}");
        }

        // ---------- Random string ----------
        static void GenerateRandomString()
        {
            int length = ReadPositiveInt("Enter the length of the random string: ");
            BufferOptions options = AskBufferOptions();

            string pool = BuildPool(options);
            var sb = new StringBuilder();
            for (int i = 0; i < length; i++)
                sb.Append(pool[Random.Shared.Next(pool.Length)]);

            Console.WriteLine($"Selected options: {options}");
            Console.WriteLine($"Random string of length {length}: {sb.ToString()}");
        }

        static string BuildPool(BufferOptions options)
        {
            var pool = new StringBuilder();

            if (options.HasFlag(BufferOptions.Uppercase))
                pool.Append(UppercaseBuffer);
            if (options.HasFlag(BufferOptions.Lowercase))
                pool.Append(LowercaseBuffer);
            if (options.HasFlag(BufferOptions.Digits))
                pool.Append(DigitsBuffer);
            if (options.HasFlag(BufferOptions.SpecialCharacters))
                pool.Append(SpecialCharactersBuffer);

            return pool.ToString();
        }

        static BufferOptions AskBufferOptions()
        {
            while (true)
            {
                BufferOptions selected = BufferOptions.None;

                if (AskYesNo("[1] Include uppercase letters?"))
                    selected |= BufferOptions.Uppercase;
                if (AskYesNo("[2] Include lowercase letters?"))
                    selected |= BufferOptions.Lowercase;
                if (AskYesNo("[3] Include digits?"))
                    selected |= BufferOptions.Digits;
                if (AskYesNo("[4] Include special characters?"))
                    selected |= BufferOptions.SpecialCharacters;

                if (selected != BufferOptions.None)
                    return selected;

                Console.WriteLine("No options selected. Please select at least one option.");
            }
        }

        // ---------- Helpers ----------
        static bool AskYesNo(string question)
        {
            while (true)
            {
                Console.Write(question + " (Yes / No) ");
                string answer = Console.ReadLine()?.Trim().ToLower() ?? "";

                if (answer == "yes") return true;
                if (answer == "no") return false;

                Console.WriteLine("Invalid input. Please enter 'Yes' or 'No'.");
            }
        }

        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Invalid input. Please enter a whole number.");
            }
        }

        static int ReadPositiveInt(string message)
        {
            while (true)
            {
                int value = ReadInt(message);

                if (value > 0) return value;

                Console.WriteLine("Please enter a positive number.");
            }
        }

    }
}