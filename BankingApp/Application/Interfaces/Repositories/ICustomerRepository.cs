using BankingApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApp.Application.Interfaces.Repositories
{
    public interface ICustomerRepository
    {
        /// <summary>
        /// Add new customer
        /// </summary>
        /// <param name="customer"></param>
        /// <returns>Created customer</returns>
        Customer Add(Customer customer); 

        /// <summary>
        /// Get customer by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Customer</returns>
        Customer GetById(Guid id); 

        /// <summary>
        /// Get customer by id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="customer"></param>
        /// <returns>Customer</returns>
        bool TryGet(Guid id, out Customer? customer); 

        /// <summary>
        /// Get all customers
        /// </summary>
        /// <returns>Array of customers</returns>
        Customer[] GetAll();  

        /// <summary>
        /// Remove customer
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Remove(Guid id);
    }
}
