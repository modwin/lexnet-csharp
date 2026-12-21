using System;
using System.Linq;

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
            
            
            while (!string.IsNullOrEmpty(input))
            {
                Console.WriteLine(menu);
                Console.Write("Ditt menyval:");
                input = Console.ReadLine()?.Trim() ?? string.Empty;
                
            }
        }

        private void Quit()
        {
            _isRunning = false;
        }
    }
}