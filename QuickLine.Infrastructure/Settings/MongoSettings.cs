namespace QuickLine.Infrastructure.Settings;


public class MongoSettings
{
    public string ConnectionString { get; set; } = "";
    public string DatabaseName { get; set; } = "";
    public string UsersCollectionName { get; set; } = "";
    public string ReservationsCollection { get; set; } = "";
    public string QueueCollectionName { get; set; } = "";
}