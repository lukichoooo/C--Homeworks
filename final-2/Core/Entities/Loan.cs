using Core.Enums;

namespace Core.Entities
{
    public class Loan
    {
        public int Id { get; set; }
        public DateTime LoanTime { get; set; }
        public TimeSpan Period { get; set; }
        public decimal Amount { get; set; }
        public CurrencyType Currency { get; set; }
        public LoanStatus Status { get; set; }
        public LoanType Type { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; } = null;
    }
}
