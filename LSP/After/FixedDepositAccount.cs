namespace LSP.After
{
    class FixedDepositAccount : Account
    {
        public FixedDepositAccount(string name, decimal balance) : base(name, balance)
        {
            Name = name;
            Balance = balance;
        }

        public override void Deposit(decimal amount)
        {
            Balance += amount;
        }
    }
}
