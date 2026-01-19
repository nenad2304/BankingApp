using BankingApp.Application.Interfaces.Repositories;
using BankingApp.Domain.Entities;
using System.Collections.Concurrent;

namespace BankingApp.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ConcurrentDictionary<Guid, Account> _accounts = new();

        /// <summary>
        /// Add a new account
        /// </summary>
        /// <param name="account"></param>
        /// <returns>Created account</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Account Add(Account account)
        {
            if (!_accounts.TryAdd(account.Id, account))
            {
                throw new InvalidOperationException($"Account with id '{account.Id}' already exists.");
            }

            return account;
        }

        /// <summary>
        /// Get all accounts
        /// </summary>
        /// <returns>Array of accounts</returns>
        public Account[] GetAll()
        {
            return _accounts.Values.ToArray();
        }

        /// <summary>
        /// Get account by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Account</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Account GetById(Guid id)
        {
            if (!_accounts.TryGetValue(id, out var account))
            {
                throw new InvalidOperationException($"Account with id '{id}' was not found.");
            }

            return account;
        }

        /// <summary>
        /// Get account by id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="account"></param>
        /// <returns>Search result</returns>
        public bool TryGet(Guid id, out Account? account)
        {
            var found = _accounts.TryGetValue(id, out var existing);
            account = existing;
            return found;
        }

        /// <summary>
        /// Get account by account number
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <param name="account"></param>
        /// <returns></returns>

        public bool TryGetByAccountNumber(string accountNumber, out Account? account)
        {
            account = null;
            foreach (var acc in _accounts.Values)
            {
                if (string.Equals(acc.AccountNumber, accountNumber, StringComparison.OrdinalIgnoreCase))
                {
                    account = acc;
                    return true;
                }
            }
            return false;
        }
    }
}
