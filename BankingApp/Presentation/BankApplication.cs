using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces.Services;
using BankingApp.Domain.Entities;
using BankingApp.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace BankingApp.Presentation
{
    public class BankApplication
    {
        private readonly IAccountService _accountService;

        #region public methods

        public BankApplication(IAccountService accountService)
        {
            _accountService = accountService ?? throw new ArgumentNullException(nameof(accountService));
        }

        public void Run()
        {
            Console.WriteLine("Starting simple bank application!");
            RunApp();
        }

        #endregion

        #region private methods

        /// <summary>
        /// Main application loop
        /// </summary>
        private void RunApp()
        {
            while (true)
            {
                Console.WriteLine("\n--- Main menu ---");
                Console.WriteLine("1) Create new account");
                Console.WriteLine("2) Deposit");
                Console.WriteLine("3) Withdraw");
                Console.WriteLine("4) Transfer between accounts");
                Console.WriteLine("5) List all accounts");
                Console.WriteLine("0) Exit");
                Console.Write("Choose one of avaliable services: ");

                var service = Console.ReadLine();

                try
                {
                    switch (service)
                    {
                        case "1":
                            CreateAccount();
                            break;
                        case "2":
                            AddDeposit();
                            break;
                        case "3":
                            Withdraw();
                            break;
                        case "4":
                            TransferFunds();
                            break;
                        case "5":
                            GetAllAccounts();
                            break;
                        case "0":
                            Console.WriteLine("Goodbye, have a nice day.");
                            return;
                        default:
                            Console.WriteLine("Unknown service. Please choose something beetween 0 and 5.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Transfers funds between accounts
        /// </summary>
        private void TransferFunds()
        {
            Console.WriteLine("\n--- Transfer ---");
            Console.Write("Enter FROM account number: ");

            var fromNumber = Console.ReadLine() ?? string.Empty;
            var fromAccount = _accountService.GetAccountByNumber(fromNumber);
            if (fromAccount == null)
            {
                Console.WriteLine($"Account with number '{fromNumber}' was not found.");
                return;
            }

            Console.Write("Enter TO account number: ");
            var toNumber = Console.ReadLine() ?? string.Empty; 
            var toAccount = _accountService.GetAccountByNumber(toNumber);
            if (toAccount == null)
            {
                Console.WriteLine($"Account with number '{toNumber}' was not found.");
                return;
            }

            var amount = ReadDecimalWithPrompt("Enter amount to transfer: ");

            var transferRequest = new TransferRequest
            {
                FromAccountId = fromAccount.Id,
                ToAccountId = toAccount.Id,
                Amount = amount
            };

            _accountService.Transfer(transferRequest);

            Console.WriteLine("Transfer successful.");
            Console.WriteLine($"Transferd found from account ({fromAccount.AccountNumber}): new balance {_accountService.GetBalance(fromAccount.Id):C}");
            Console.WriteLine($"to account ({toAccount.AccountNumber}): new balance {_accountService.GetBalance(toAccount.Id):C}");
        }

        /// <summary>
        /// Withdraws funds
        /// </summary>
        private void Withdraw()
        {
            Console.WriteLine("\n--- Withdraw ---");
            Console.Write("Enter account number: ");
            var accountNumber = Console.ReadLine() ?? string.Empty;
            var account = _accountService.GetAccountByNumber(accountNumber);
            if (account == null)
            {
                Console.WriteLine($"Account with number '{accountNumber}' was not found.");
                return;
            }

            var amount = ReadDecimalWithPrompt("Enter amount to withdraw: ");


            var withdrawRequest = new WithdrawRequest { AccountId = account.Id, Amount = amount };
            _accountService.Withdraw(withdrawRequest);
            Console.WriteLine($"Withdrawal successful. New balance: {_accountService.GetBalance(account.Id):C}");
        }

        /// <summary>
        /// Adds deposit
        /// </summary>
        private void AddDeposit()
        {
            Console.WriteLine("\n--- Add new deposit ---");
            Console.Write("Enter account number: ");
            var accountNumber = Console.ReadLine() ?? string.Empty;

            var account = _accountService.GetAccountByNumber(accountNumber);
            if (account == null)
            {
                Console.WriteLine($"Account with number '{accountNumber}' was not found.");
                return;
            }

            var amount = ReadDecimalWithPrompt("Enter amount to deposit: ");

            var depositRequest = new DepositRequest { AccountId = account.Id, Amount = amount };
            _accountService.AddDeposit(depositRequest);
            Console.WriteLine($"Deposit added successful. New balance: {_accountService.GetBalance(account.Id):C}");
        }

        /// <summary>
        /// Creates new account
        /// </summary>
        private void CreateAccount()
        {
            Console.WriteLine("\n--- Create new account ---");

            Console.Write("Enter first name: ");
            var customerName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(customerName))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }

            Console.Write("Enter last name: ");
            var customerLastName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(customerLastName))
            {
                Console.WriteLine("Last name cannot be empty.");
                return;
            }

            var customerDateOfBirth = ReadDateOfBirthWithPrompt("Enter date of birth: ");

            Console.Write("Enter address: ");
            var customerAddress = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(customerAddress))
            {
                Console.WriteLine("Address cannot be empty.");
                return;
            }

            var initialDeposit = ReadDecimalWithPrompt("Enter initial deposit amount: ");

            var accountCreateRequest = new CreateAccountRequest
            {
                FirstName = customerName,
                LastName = customerLastName,
                DateOfBirth = customerDateOfBirth,
                Address = customerAddress,
                InitialDeposit = initialDeposit
            };
             
            var customer = _accountService.CreateAccount(accountCreateRequest);

            Console.WriteLine($"\nAccount created for {customer.FirstName } {customer.LastName}, day of birth: {customer.DateOfBirth.Year}, adress: {customer.Address}.");
            Console.WriteLine($"Account Number: {customer.AccountNumber}");
            Console.WriteLine($"Balance: {customer.Balance:C}");
             
        }

        /// <summary>
        /// Gets all accounts
        /// </summary>
        private void GetAllAccounts()
        {
            Console.WriteLine("\n--- All accounts ---");
            var accounts = _accountService.GetAllAccounts();

            if (accounts.Length > 0)
            {
                foreach (var acc in accounts)
                {
                    Console.WriteLine($"Customer: {acc.FirstName} {acc.LastName}, Account number: {acc.AccountNumber}, Balance: {acc.Balance:C}");
                }
            }
            else
            {
                Console.WriteLine("No accounts found.");
            }
        }

        /// <summary>
        /// Reads decimal with prompt
        /// </summary>
        /// <param name="prompt"></param>
        /// <returns></returns>
        private static decimal ReadDecimalWithPrompt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();

                if (decimal.TryParse(input, out var amount) && amount > 0)
                {
                    return amount;
                }
                
                Console.WriteLine("Invalid amount. Please enter a non-negative numeric value.");
                
            }
        }

        /// <summary>
        /// Reads date with prompt
        /// </summary>
        /// <param name="prompt"></param>
        /// <returns></returns>
        private static DateTime ReadDateOfBirthWithPrompt(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (format: YYYY-MM-DD or DD.MM.YYYY): ");
                var input = Console.ReadLine()?.Trim() ?? string.Empty;
                 
                if (DateTime.TryParse(input, out var date))
                { 
                    if (date > DateTime.Today)
                    {
                        Console.WriteLine("Date of birth cannot be in the future. Please try again.");
                        continue;
                    }

                    return date;
                }

                Console.WriteLine("Invalid date format. Please enter a valid date (e.g., 2000-01-15 or 15.01.2000).");
            }
        }

        #endregion
    }
}