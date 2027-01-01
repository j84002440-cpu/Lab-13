class Program
{
    static void Main()
    {
        // DatabaseConnection connection = DatabaseConnection.GetInstance();
        // connection.Connect();

        ATMFacade atmFacade = new ATMFacade();
        atmFacade.WithdrawCash();
    }
}
