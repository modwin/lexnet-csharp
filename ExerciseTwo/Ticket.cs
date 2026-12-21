using System;

namespace ExerciseTwo;

/**
 * Enkel dataklass för att representera biljettpris.
 */
public record Ticket
{
    public int Age { get; }
    public string Category { get; }
    public int Price { get; }
    
    public Ticket(int age)
    {
        if (age < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Ålder kan inte vara negativ.");
        }

        Age = age;
        (Category, Price) = GetPricing(age);
    }
    
    private static (string Category, int Price) GetPricing(int age)
    {
        // Kontrollera först om personen är ungdom eller barn (under 20).
        if (age < 20)
        {
            // Barn under 5 år går gratis
            if (age < 5)
            {
                return ("Barnpris (gratis)", 0);
            }
            return ("Ungdomspris", 80);
        }

        // Annars kontrolleras om personen är pensionär (över 64 år)
        if (age > 64)
        {
            // Pensionärer över 100 år går gratis
            if (age > 100)
            {
                return ("Pensionärspris (gratis)", 0);
            }
            else
            {
                return ("Pensionärspris", 90);
            }
        }

        // Övriga betalar standardpris (vuxna 20–64 år)
        return ("Standardpris", 120);
    }
    
    public override string ToString() => $"{Category}: {Price}kr";
}