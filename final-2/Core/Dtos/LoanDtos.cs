using System.Text.Json.Serialization;
using Core.Enums;

namespace Core.Dtos
{
    public class LoanDto
    {
        public int Id { get; set; }
        public DateTime LoanTime { get; set; }
        public TimeSpan Period { get; set; }
        public decimal Amount { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public CurrencyType Currency { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public LoanStatus Status { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public LoanType Type { get; set; }

        public int UserId { get; set; }

        public LoanDto() { }

        public LoanDto(int id, DateTime loanTime, TimeSpan period, decimal amount,
                       CurrencyType currency, LoanStatus status, LoanType type, int userId)
        {
            Id = id;
            LoanTime = loanTime;
            Period = period;
            Amount = amount;
            Currency = currency;
            Status = status;
            Type = type;
            UserId = userId;
        }
    }
}

