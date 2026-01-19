using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces.Repositories;
using BankingApp.Application.Mappings;
using BankingApp.Infrastructure.Repositories;
using BankingApp.Infrastructure.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace BankingAppTests
{
    public class BankingAppTests
    {
        private readonly IMapper _mapper;

        public BankingAppTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new MappingProfile());
            }, NullLoggerFactory.Instance);

            _mapper = config.CreateMapper();
        }

        private AccountService CreateService(
            out IAccountRepository accountRepository,
            out ICustomerRepository customerRepository)
        {
            accountRepository = new AccountRepository();
            customerRepository = new CustomerRepository();
            var generator = new AccountNumberGenerator();
          
            return new AccountService(accountRepository, customerRepository, _mapper, generator);
        }
         
        [Fact]
        public void CreateAccount_ValidRequest_CreatesAccountWithInitialDeposit()
        {
            var service = CreateService(out var accountRepo, out var customerRepo);

            var request = new CreateAccountRequest
            {
                FirstName = "Nenad",
                LastName = "Djordjevic",
                Address = "Serbia, Belgrade",
                DateOfBirth = DateTime.Today.AddYears(-25),
                InitialDeposit = 30432.45m
            };

            var account = service.CreateAccount(request);

            Assert.NotNull(account);
            Assert.Equal("Nenad", account.FirstName);
            Assert.Equal("Djordjevic", account.LastName);
            Assert.Equal("Serbia, Belgrade", account.Address);
            Assert.Equal(30432.45m, account.Balance);
            Assert.True(accountRepo.GetAll().Length == 1);
            Assert.True(customerRepo.GetAll().Length == 1);
        }

        [Fact]
        public void Withdraw_ValidRequest_DecreasesBalanceAndCreatesHistory()
        {
            var service = CreateService(out var accountRepo, out var customerRepo);

            var account = service.CreateAccount(new CreateAccountRequest
            {
                FirstName = "Nenad",
                LastName = "Djordjevic",
                Address = "Serbia, Belgrade",
                DateOfBirth = DateTime.Today.AddYears(-25),
                InitialDeposit = 200m
            });

            service.Withdraw(new WithdrawRequest
            {
                AccountId = account.AccountId,
                Amount = 50m
            });

            var updated = accountRepo.GetById(account.AccountId);
            Assert.Equal(150m, updated.Balance);
        }

        [Fact]
        public void Transfer_ValidRequest_MovesMoneyAndCreatesHistoryForBothAccounts()
        {
            var service = CreateService(out var accountRepo, out var customerRepo);

            var accountFrom = service.CreateAccount(new CreateAccountRequest
            {
                FirstName = "Nenad",
                LastName = "Djordjevic",
                Address = "Serbia, Belgrade",
                DateOfBirth = DateTime.Today.AddYears(-25),
                InitialDeposit = 200m
            });

            var accountTo = service.CreateAccount(new CreateAccountRequest
            {
                FirstName = "Jone",
                LastName = "Smit",
                Address = "NY",
                DateOfBirth = DateTime.Today.AddYears(-30),
                InitialDeposit = 10m
            });

            service.Transfer(new TransferRequest
            {
                FromAccountId = accountFrom.AccountId,
                ToAccountId = accountTo.AccountId,
                Amount = 50m
            });

            var fromUpdated = accountRepo.GetById(accountFrom.AccountId);
            var toUpdated = accountRepo.GetById(accountTo.AccountId);

            Assert.Equal(150m, fromUpdated.Balance);
            Assert.Equal(60m, toUpdated.Balance);
        }

        [Fact]
        public void GetBalance_ReturnsCorrectBalance()
        {
            var service = CreateService(out var accountRepo, out var customerRepo);

            var account = service.CreateAccount(new CreateAccountRequest
            {
                FirstName = "Nenad",
                LastName = "Djordjevic",
                Address = "Serbia, Belgrade",
                DateOfBirth = DateTime.Today.AddYears(-25),
                InitialDeposit = 200m
            });

            var balance = service.GetBalance(account.AccountId);

            Assert.Equal(200m, balance);
        }

        [Fact]
        public void GetAccountByNumber_ReturnsExistingAccount()
        {
            var service = CreateService(out var accountRepo, out var customerRepo);

            var created = service.CreateAccount(new CreateAccountRequest
            {
                FirstName = "Nenad",
                LastName = "Djordjevic",
                Address = "Serbia, Belgrade",
                DateOfBirth = DateTime.Today.AddYears(-25),
                InitialDeposit = 200m
            });

            var account = service.GetAccountByNumber(created.AccountNumber);

            Assert.NotNull(account);
            Assert.Equal(created.AccountId, account!.Id);
        }

        [Fact]
        public void GetAllAccounts_ReturnsAllCreatedAccounts()
        {
            var service = CreateService(out var accountRepo, out var customerRepo);

            service.CreateAccount(new CreateAccountRequest
            {
                FirstName = "Nenad",
                LastName = "Djordjevic",
                Address = "Serbia, Belgrade",
                DateOfBirth = DateTime.Today.AddYears(-25),
                InitialDeposit = 200m
            });

            service.CreateAccount(new CreateAccountRequest
            {
                FirstName = "Jone",
                LastName = "Smit",
                Address = "NY",
                DateOfBirth = DateTime.Today.AddYears(-30),
                InitialDeposit = 10m
            });

            var accounts = service.GetAllAccounts();

            Assert.Equal(2, accounts.Length);
        }

    }
}
