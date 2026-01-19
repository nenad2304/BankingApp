using BankingApp.Application.Interfaces.Repositories;

namespace BankingApp.Infrastructure.Repositories
{
    public class AccountNumberGenerator : IAccountNumberGenerator
    {
        private long _sequence = 0;

        /// <summary>
        /// Generates a new account number
        /// </summary>
        /// <returns></returns>
        public string Generate()
        {
            var next = Interlocked.Increment(ref _sequence);
            var year = DateTime.UtcNow.Year;
            return $"ACC-{year}-{next:D6}";
        }
    }
}
