using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces.Repositories;
using BankingApp.Application.Interfaces.Services;
using BankingApp.Domain.Entities;

namespace BankingApp.Infrastructure.Services
{ 
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IAccountNumberGenerator _accountNumberGenerator;
        private readonly IMapper _mapper;

        private readonly object _syncRoot = new();

        public AccountService(IAccountRepository accountRepository, ICustomerRepository customerRepository, IMapper mapper, IAccountNumberGenerator accountNumberGenerator)
        {
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
            _accountNumberGenerator = accountNumberGenerator;
            _mapper = mapper;
        }

        /// <summary>
        /// Deposits the specified amount.
        /// </summary>
        /// <param name="request"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public void AddDeposit(DepositRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(request), "Deposit amount must be positive.");

            var account = _accountRepository.GetById(request.AccountId);

            account.Deposit(request.Amount);

        }

        /// <summary>
        /// Creates the account.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="Exception"></exception>
        public CreateAccountResponse CreateAccount(CreateAccountRequest request)
        {
            var response = new CreateAccountResponse();

            if (string.IsNullOrWhiteSpace(request.FirstName))
                throw new ArgumentException("First name must be provided.");

            if (request.InitialDeposit < 0)
                throw new ArgumentOutOfRangeException("Initial deposit cannot be negative.");

            if (string.IsNullOrWhiteSpace(request.LastName))
                throw new ArgumentException("Last name must be provided.");
             
            if (request.DateOfBirth.AddYears(18) > DateTime.Today)
                throw new ArgumentException("Must be at least 18 years old to create an account.");

            var customer = _mapper.Map<Customer>(request);

            customer.Id = Guid.NewGuid(); 
            customer.CreatedAtUtc = DateTime.UtcNow;

            _customerRepository.Add(customer);
            _mapper.Map(customer, response);

            try
            {
                var account = _mapper.Map<Account>(request);
                account.Id = Guid.NewGuid();
                account.AccountNumber = _accountNumberGenerator.Generate();
                account.Balance = account.InitialDeposit;
                account.CreatedAtUtc = DateTime.UtcNow;
                account.UpdatedAtUtc = DateTime.UtcNow;
                account.CustomerId = customer.Id;

                _accountRepository.Add(account);

                _mapper.Map(account, response);
                return response;
            }
            catch (Exception e)
            { 
                _customerRepository.Remove(customer.Id);
                throw new Exception($"Failed to create account.{e.Message}");
            } 
        }

        /// <summary>
        /// Gets the account by number.
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        public AccountResponse? GetAccountByNumber(string accountNumber)
        {
            if (_accountRepository.TryGetByAccountNumber(accountNumber, out var account))
            {
                return _mapper.Map<AccountResponse>(account);
            }  

            return null;
        }

        /// <summary>
        /// Gets all accounts.
        /// </summary>
        /// <returns></returns>
        public AllAccountsResponse[] GetAllAccounts()
        {
            var accounts = _accountRepository.GetAll();
            var customers = _customerRepository.GetAll();

            var customerLookup = customers.ToDictionary(c => c.Id);

            var responses = _mapper.Map<AllAccountsResponse[]>(accounts);

            for (int i = 0; i < accounts.Length; i++)
            {
                var account = accounts[i];
                var response = responses[i];

                if (customerLookup.TryGetValue(account.CustomerId, out var customer))
                {
                    response.FirstName = customer.FirstName;
                    response.LastName = customer.LastName;
                }
            }

            return responses;
        }

        /// <summary>
        /// Gets the balance.
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public decimal GetBalance(Guid accountId)
        {
            var account = _accountRepository.GetById(accountId);
            return account.Balance;
        }

        /// <summary>
        /// Transfers the specified request.
        /// </summary>
        /// <param name="request"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public void Transfer(TransferRequest request)
        {
            if (request.FromAccountId == request.ToAccountId)
                throw new ArgumentException("Cannot transfer to the same account.", nameof(request));

            if (request.Amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(request), "Transfer amount must be positive.");

            lock (_syncRoot)
            {
                var accountFrom = _accountRepository.GetById(request.FromAccountId);
                var accountTo = _accountRepository.GetById(request.ToAccountId);

                if (accountFrom.Balance < request.Amount)
                    throw new InvalidOperationException("Insufficient funds for transfer.");

                accountFrom.Withdraw(request.Amount);
                accountTo.Deposit(request.Amount);
            }
        }

        /// <summary>
        /// Withdraws the specified request.
        /// </summary>
        /// <param name="request"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public void Withdraw(WithdrawRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(request), "Withdrawal amount must be positive.");

            var account = _accountRepository.GetById(request.AccountId);
            account.Withdraw(request.Amount);
        }
    }
}
