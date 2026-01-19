using BankingApp.Application.Interfaces.Repositories;
using BankingApp.Domain.Entities;
using System.Collections.Concurrent;

namespace BankingApp.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ConcurrentDictionary<Guid, Customer> _customers = new();

        /// <summary>
        /// Add new customer
        /// </summary>
        /// <param name="customer"></param>
        /// <returns>Created customer</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Customer Add(Customer customer)
        {
            if (!_customers.TryAdd(customer.Id, customer))
            {
                throw new InvalidOperationException($"Customer with id '{customer.Id}' already exists.");
            }

            return customer;
        }

        /// <summary>
        /// Get all customers
        /// </summary>
        /// <returns>Array of customers</returns>
        public Customer[] GetAll()
        {
            return _customers.Values.ToArray();
        }

        /// <summary>
        /// Get customer by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Search result</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public Customer GetById(Guid id)
        {
            if (!_customers.TryGetValue(id, out var customer))
            {
                throw new InvalidOperationException($"Customer with id '{id}' was not found.");
            }

            return customer;
        }

        /// <summary>
        /// Remove customer
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns> 
        public bool Remove(Guid id)
        {
            return _customers.TryRemove(id, out _);
        }

        /// <summary>
        /// Get customer by id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="customer"></param>
        /// <returns></returns>
        public bool TryGet(Guid id, out Customer? customer)
        {
            var found = _customers.TryGetValue(id, out var existing);
            customer = existing;
            return found;
        }
    }
}
