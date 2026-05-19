using CustomerManagementSystem.Entity;
using CustomerManagementSystem.Repository.Defination;
using CustomerManagementSystem.Service.Defination;


namespace CustomerManagementSystem.Service.Implementation
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }
        public async Task<Customer> Add(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }
            return await _repository.Add(customer);
        }

        public async Task<bool> Delete(Customer customer)
        {
            return await _repository.Delete(customer);
        }

        public async Task<List<Customer>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _repository.GetAllAsync(page, pageSize);
        }

        public  async Task<Customer> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public Task<Customer> Update(Customer customer)
        {
            if ( _repository == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }
            return _repository.Update(customer);
        }
    }
}
