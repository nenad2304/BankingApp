 
namespace BankingApp.Application.Interfaces.Repositories
{
    public interface IAccountNumberGenerator
    {
        /// <summary>
        /// Generates account number
        /// </summary>
        /// <returns></returns>
        string Generate();
    }
}
