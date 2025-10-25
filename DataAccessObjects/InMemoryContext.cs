using BusinessObjects;

namespace DataAccessObjects
{
    public class InMemoryContext
    {
        // ====== Danh sách dữ liệu giả (in-memory) ======
        public List<Customer> Customers { get; } = new()
        {
            new Customer { CustomerID = 1, CustomerFullName = "William Shakespeare", Telephone = "0903939393", EmailAddress = "william@fuminihotel.org", CustomerBirthday = new(1990, 2, 2), CustomerStatus = 1, Password = "123@" },
            new Customer { CustomerID = 2, CustomerFullName = "Elizabeth Taylor", Telephone = "0903939377", EmailAddress = "elizabeth@fuminihotel.org", CustomerBirthday = new(1991, 3, 3), CustomerStatus = 1, Password = "144@" },
            new Customer { CustomerID = 3, CustomerFullName = "James Cameron", Telephone = "0903946582", EmailAddress = "james@fuminihotel.org", CustomerBirthday = new(1992, 11, 10), CustomerStatus = 1, Password = "443@" }
        };

        public List<RoomType> RoomTypes { get; } = new()
        {
            new RoomType { RoomTypeID = 1, RoomTypeName = "Standard room", TypeDescription = "Basic amenities" },
            new RoomType { RoomTypeID = 2, RoomTypeName = "Suite", TypeDescription = "More space and living area" },
            new RoomType { RoomTypeID = 3, RoomTypeName = "Deluxe", TypeDescription = "Sea view or balcony" }
        };

        public List<RoomInformation> Rooms { get; } = new()
        {
            new RoomInformation { RoomID = 1, RoomNumber = "2364", RoomDescription = "Basic single room", RoomMaxCapacity = 2, RoomPricePerDate = 149, RoomStatus = 1, RoomTypeID = 1 },
            new RoomInformation { RoomID = 2, RoomNumber = "3345", RoomDescription = "Deluxe room with balcony", RoomMaxCapacity = 4, RoomPricePerDate = 299, RoomStatus = 1, RoomTypeID = 3 },
            new RoomInformation { RoomID = 3, RoomNumber = "4432", RoomDescription = "Suite large room", RoomMaxCapacity = 5, RoomPricePerDate = 199, RoomStatus = 1, RoomTypeID = 2 }
        };
    }
}
