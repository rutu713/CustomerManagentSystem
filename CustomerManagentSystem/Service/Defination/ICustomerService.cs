using System.Collections.Generic;
using CustomerManagementSystem.Entity;

namespace CustomerManagementSystem.Service.Defination
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllAsync(int page = 1, int pageSize = 10);

        Task<Customer> GetById(int id);

        Task<Customer> Add(Customer customer);

        Task<Customer> Update(Customer customer);

        Task<bool> Delete(Customer customer);



    }
}