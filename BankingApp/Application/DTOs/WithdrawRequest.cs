
namespace BankingApp.Application.DTOs
{
    public class WithdrawRequest
    {
        public Guid AccountId { get; init; }
        public decimal Amount { get; init; }
    }
}
