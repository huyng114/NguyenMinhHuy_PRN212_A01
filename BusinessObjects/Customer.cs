    namespace BusinessObjects
    {
        public class Customer
        {
            public int CustomerID { get; set; }
            public string CustomerFullName { get; set; }
            public string Telephone { get; set; }
            public string EmailAddress { get; set; }
            public DateTime CustomerBirthday { get; set; }
            public int CustomerStatus { get; set; } // 1 active, 2 deleted
            public string Password { get; set; }
            public string Role { get; set; } = "Customer";
        }
    }
