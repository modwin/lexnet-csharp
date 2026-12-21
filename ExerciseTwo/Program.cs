using System;

namespace ExerciseTwo
{
    internal class Program
    {
        private bool _isRunning = true;
        private readonly Checkout _checkout = new Checkout();

        public static void Main()
        {
            new Program().Run();
        }

        private void Run()
        {
            while (_isRunning)
            {
                MainMenu();
            }
        }

        private void MainMenu()
        {
            string? input = "";
            const string menu =
                "\n=== Huvudmeny ===\n" +
                "Navigera genom att skriva in en siffra för att testa olika funktioner:\n" +
                "1. Visa biljettpris för en person\n" +
                "2. Räkna ut biljettpris för ett helt sällskap\n" +
                "3. Upprepa en text tio gånger\n" +
                "4. Plocka ut det tredje ordet i en mening\n" +
                "0. Avsluta programmet";


            Console.WriteLine(menu);
            Console.Write("Ditt menyval:");
            input = Console.ReadLine()?.Trim() ?? string.Empty;
            switch (input)
            {
                case "1":
                    ShowTicketPrice();
                    break;
                case "2":
                    ShowGroupPrice();
                    break;
                case "3":
                    RepeatTextTenTimes();
                    break;
                case "4":
                    ShowThirdWord();
                    break;
                case "0":
                    Quit();
                    break;
                default:
                    Console.WriteLine("Felaktig input. Ange en siffra mellan 0 och 4.");
                    break;
            }
        }

        private static void ShowTicketPrice()
        {
            Console.WriteLine("\n--- Biljettpris för en person ---");
            int age = ReadValidInt("Ange ålder: ", minValue: 0);
            var ticket = new Ticket(age);
            Console.WriteLine(ticket);
        }

        private void ShowGroupPrice()
        {
            Console.WriteLine("\n--- Biljettpris för ett sällskap ---");
            _checkout.ClearTickets();

            int groupSize = ReadValidInt("Hur många personer ska gå på bio? ", minValue: 1);

            for (int i = 1; i <= groupSize; i++)
            {
                int age = ReadValidInt($"Ange ålder för person {i}: ", minValue: 0);
                _checkout.AddTicket(new Ticket(age));
            }

            Console.WriteLine("\n--- Sammanfattning ---");
            Console.WriteLine($"Antal personer: {_checkout.TicketCount}");
            Console.WriteLine($"Totalkostnad för hela sällskapet: {_checkout.CalculatePrice()}kr");
        }

        private void ShowThirdWord()
        {
            Console.WriteLine("\n--- Det tredje ordet ---");

            while (true)
            {
                Console.Write("Ange en mening med minst 3 ord: ");
                string sentence = Console.ReadLine() ?? string.Empty;

                var words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (words.Length >= 3)
                {
                    Console.WriteLine($"Det tredje ordet är: {words[2]}");
                    return;
                }

                Console.WriteLine("Meningen måste innehålla minst 3 ord. Försök igen.");
            }
        }

        private void RepeatTextTenTimes()
        {
            Console.WriteLine("\n--- Upprepa tio gånger ---");
            string text;

            while (true)
            {
                Console.Write("Ange valfri text: ");
                text = (Console.ReadLine() ?? string.Empty).Trim();

                if (!string.IsNullOrWhiteSpace(text))
                {
                    break;
                }

                Console.WriteLine("Texten kan inte vara tom. Försök igen.");
            }

            for (int i = 1; i <= 10; i++)
            {
                Console.Write(i < 10 ? $"{i}. {text}, " : $"{i}. {text}");
            }

            Console.WriteLine();
        }

        private static int ReadValidInt(string prompt, int minValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? string.Empty;

                if (int.TryParse(input, out int value) && value >= minValue)
                {
                    return value;
                }

                Console.WriteLine($"Felaktig input. Ange ett heltal som är minst {minValue}.");
            }
        }

        private void Quit()
        {
            _isRunning = false;
        }
    }
}