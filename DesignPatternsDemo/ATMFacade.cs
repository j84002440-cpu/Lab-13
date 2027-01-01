class ATMFacade
{
    private readonly Account _account;
    private readonly Balance _balance;
    private readonly ATM _atm;

    public ATMFacade()
    {
        _account = new Account();
        _balance = new Balance();
        _atm = new ATM();
    }

    public void WithdrawCash()
    {
        _account.Verify();
        _balance.CheckBalance();
        _atm.DispenseCash();
    }
}
