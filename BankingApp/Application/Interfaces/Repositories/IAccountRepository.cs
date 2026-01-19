using BankingApp.Domain.Entities;

namespace BankingApp.Application.Interfaces.Repositories
{
    public interface IAccountRepository
    {
        /// <summary>
        /// Adds new account
        /// </summary>
        /// <param name="account"></param>
        /// <returns>New created account</returns>
        Account Add(Account account);

        /// <summary>
        /// Returns account by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Account</returns>
        Account GetById(Guid id);     

        /// <summary>
        /// Returns account by id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="account"></param>
        /// <returns>Searched account</returns>
        bool TryGet(Guid id, out Account? account);

        /// <summary>
        /// Returns account by account number
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <param name="account"></param>
        /// <returns>Searched account</returns>
        bool TryGetByAccountNumber(string accountNumber, out Account? account); 
        
        /// <summary>
        /// Returns all accounts
        /// </summary>
        /// <returns>Array of accounts</returns>
        Account[] GetAll();
    }
}
