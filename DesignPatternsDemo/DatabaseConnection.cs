class DatabaseConnection
{
    private static readonly DatabaseConnection _instance = new DatabaseConnection();

    private DatabaseConnection()
    {
    }

    public static DatabaseConnection GetInstance()
    {
        return _instance;
    }

    public void Connect()
    {
        Console.WriteLine("Connected to the database.");
    }
}
