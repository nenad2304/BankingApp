
namespace BankingApp.Application.DTOs
{
    public class TransferRequest
    {
        public Guid FromAccountId { get; init; }
        public Guid ToAccountId { get; init; }
        public decimal Amount { get; init; }
    }
}
