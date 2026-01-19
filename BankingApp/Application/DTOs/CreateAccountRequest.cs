
namespace BankingApp.Application.DTOs
{
    public class CreateAccountRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } = string.Empty;
        public decimal InitialDeposit { get; set; }
    }
}
