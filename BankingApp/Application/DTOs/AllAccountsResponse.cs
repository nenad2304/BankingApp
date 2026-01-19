
namespace BankingApp.Application.DTOs
{
    public class AllAccountsResponse
    { 
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty; 
        public decimal Balance { get; set; }
    }
}
