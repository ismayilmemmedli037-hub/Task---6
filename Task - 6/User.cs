using Bank;

namespace UserNamespace
{
    public class User
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public Card CreditCard { get; set; }
        public OperationTransaction[] Transactions { get; set; } = new OperationTransaction[100];
        public int TransactionCount { get; set; }
    }
}