using System.Collections.Generic;

namespace ExerciseTwo;
/**
 * Klass för att spara biljetter och beräkna kostnaden för dem som ska köpas då
 *  Program är i "kassan".
 */
internal class Checkout
{
    private List<Ticket> _tickets = [];
    
    public int TicketCount => _tickets.Count;
    
    public int? CalculatePrice()
    {
        int? total = 0;
        foreach (var ticket in _tickets)
        {
            total += ticket.Price;

        }
        return total;
    }

    public void AddTicket(Ticket ticket)
    {
        _tickets.Add(ticket);
    }
    
    public void ClearTickets()
    {
        _tickets.Clear();
    }
}