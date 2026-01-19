
namespace BankingApp.Application.DTOs
{
    public class CreateAccountResponse
    {
        public Guid CustomerId { get; set; }
        public Guid AccountId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } = string.Empty;
        public decimal InitialDeposit { get; set; }  
        public string AccountNumber { get; set; } = string.Empty; 
        public decimal Balance { get; set; }
    }
}
