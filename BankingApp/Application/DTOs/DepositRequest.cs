
namespace BankingApp.Application.DTOs
{
    public class DepositRequest
    {
        public Guid AccountId { get; init; }
        public decimal Amount { get; init; }
    }
}
