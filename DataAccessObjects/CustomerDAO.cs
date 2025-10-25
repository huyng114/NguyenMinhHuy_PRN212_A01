using System.Collections.Generic;
using System.Linq;
using BusinessObjects;

namespace DataAccessObjects
{
    public class CustomerDAO
    {
        private static CustomerDAO instance;
        public static CustomerDAO Instance => instance ??= new CustomerDAO();

        private readonly List<Customer> customers;

        private CustomerDAO()
        {
            customers = new List<Customer>
            {
                new Customer
                {
                    CustomerID = 1,
                    CustomerFullName = "Nguyen Van A",
                    Telephone = "0901112222",
                    EmailAddress = "a@gmail.com",
                    CustomerBirthday = new System.DateTime(2000, 5, 1),
                    CustomerStatus = 1,
                    Password = "123@"
                },
                new Customer
                {
                    CustomerID = 2,
                    CustomerFullName = "Tran Thi B",
                    Telephone = "0903334444",
                    EmailAddress = "b@gmail.com",
                    CustomerBirthday = new System.DateTime(1999, 9, 15),
                    CustomerStatus = 1,
                    Password = "123@"
                },
                new Customer
                {
                    CustomerID = 3,
                    CustomerFullName = "Le Van C",
                    Telephone = "0905556666",
                    EmailAddress = "c@gmail.com",
                    CustomerBirthday = new System.DateTime(2001, 1, 10),
                    CustomerStatus = 1,
                    Password = "123@"
                }
            };
        }

        public List<Customer> GetAll() => customers;

        public Customer? GetById(int id) =>
            customers.FirstOrDefault(c => c.CustomerID == id);

        public void Add(Customer c)
        {
            c.CustomerID = customers.Any() ? customers.Max(x => x.CustomerID) + 1 : 1;
            customers.Add(c);
        }

        public void Update(Customer c)
        {
            var existing = GetById(c.CustomerID);
            if (existing != null)
            {
                existing.CustomerFullName = c.CustomerFullName;
                existing.Telephone = c.Telephone;
                existing.EmailAddress = c.EmailAddress;
                existing.CustomerBirthday = c.CustomerBirthday;
                existing.CustomerStatus = c.CustomerStatus;
                existing.Password = c.Password;
            }
        }

        public void Delete(int id)
        {
            var c = GetById(id);
            if (c != null)
                customers.Remove(c);
        }
    }
}
