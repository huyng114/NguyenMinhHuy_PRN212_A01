using BusinessObjects;
using Repositories;
using System.Collections.Generic;

namespace Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository repo;

        // 🔹 Khởi tạo repository (có thể thay bằng DI sau)
        public CustomerService()
        {
            repo = new CustomerRepository();
        }

        // 🔹 Lấy toàn bộ danh sách khách hàng
        public List<Customer> GetAll() => repo.GetAll();

        // 🔹 Lấy khách hàng theo ID
        public Customer? GetById(int id) => repo.GetById(id);

        // 🔹 Thêm mới khách hàng
        public void Add(Customer customer) => repo.Add(customer);

        // 🔹 Cập nhật thông tin khách hàng
        public void Update(Customer customer) => repo.Update(customer);

        // 🔹 Xóa khách hàng
        public void Delete(int id) => repo.Delete(id);

        // 🔹 Tìm kiếm khách hàng theo tên hoặc email
        public List<Customer> Search(string keyword) => repo.Search(keyword);
    }
}
