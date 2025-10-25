using BusinessObjects;
using System.Collections.Generic;

namespace Repositories
{
    public interface ICustomerRepository
    {
        // 🔹 Lấy toàn bộ danh sách khách hàng
        List<Customer> GetAll();

        // 🔹 Lấy khách hàng theo ID
        Customer? GetById(int id);

        // 🔹 Thêm khách hàng mới
        void Add(Customer customer);

        // 🔹 Cập nhật khách hàng
        void Update(Customer customer);

        // 🔹 Xóa khách hàng
        void Delete(int id);

        // 🔹 Tìm kiếm khách hàng theo tên hoặc email
        List<Customer> Search(string keyword);
    }
}
