namespace QuickLine.Domain.Models;

public class Queue
{
    public int TotalQueueNumber { get; set; }
    public DateTime CreatedAt { get; set; }

    public Queue(int totalQueueNumber, DateTime createdAt)
    {
        TotalQueueNumber = totalQueueNumber;
        CreatedAt = createdAt;
    }
}