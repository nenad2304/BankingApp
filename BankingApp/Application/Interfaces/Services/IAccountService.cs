using BankingApp.Application.DTOs;

namespace BankingApp.Application.Interfaces.Services
{
    public interface IAccountService
    {
        /// <summary>
        /// Creates a new account
        /// </summary>
        /// <param name="request"></param>
        /// <returns>CreateAccountResponse</returns>
        CreateAccountResponse CreateAccount(CreateAccountRequest request);

        /// <summary>
        /// Returns all accounts
        /// </summary>
        /// <returns>Array of AllAccountsResponse</returns>
        AllAccountsResponse[] GetAllAccounts();

        /// <summary>
        /// Returns account by account number
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        AccountResponse? GetAccountByNumber(string accountNumber);

        /// <summary>
        /// Adds deposit
        /// </summary>
        /// <param name="request"></param>
        void AddDeposit(DepositRequest request);

        /// <summary>
        /// Returns balance
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        decimal GetBalance(Guid accountId);

        /// <summary>
        /// Withdraws
        /// </summary>
        /// <param name="request"></param> 
        void Withdraw(WithdrawRequest request);

        /// <summary>
        /// Transfers
        /// </summary>
        /// <param name="request"></param>
        void Transfer(TransferRequest request);
    }
}
