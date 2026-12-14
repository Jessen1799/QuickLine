namespace QuickLine.Domain.Models;

public class Reservation
{
    public Guid Id { get; set; }
    public DateTime reservationDate {get; set;}


    public Reservation()
    {
        Id = Guid.NewGuid();
    }
}