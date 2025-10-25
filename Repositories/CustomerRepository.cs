using System.Collections.Generic;
using System.Linq;
using BusinessObjects;
using DataAccessObjects;

namespace Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly CustomerDAO dao = CustomerDAO.Instance;

        public List<Customer> GetAll() => dao.GetAll();

        public Customer? GetById(int id) => dao.GetById(id);

        public void Add(Customer customer) => dao.Add(customer);

        public void Update(Customer customer) => dao.Update(customer);

        public void Delete(int id) => dao.Delete(id);

        public List<Customer> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return GetAll();

            keyword = keyword.ToLower();
            return dao.GetAll()
                      .Where(c => c.CustomerFullName.ToLower().Contains(keyword)
                               || c.EmailAddress.ToLower().Contains(keyword))
                      .ToList();
        }
    }
}
