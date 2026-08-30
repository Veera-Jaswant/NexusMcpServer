using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace NexusMcpServer.Data
{
    public class CustomerRespository
    {
        private readonly List<Customer> _customers = new List<Customer>()
        {
            new Customer(1, "John Doe", "johndoe@gmail.com", "USA"),
            new Customer(2, "Jane Smith", "janesmith@gmail.com", "Canada"),
            new Customer(3, "Bob Johnson", "bob@gmail.com", "UK"),
            new Customer(4, "Alice Brown", "alice@gmail.com", "Australia"),
        };


        private readonly List<Order> _orders = new List<Order>()
        {
            new Order(1, "Product A", 10.99m, 10.99m, new DateTime(2026, 1, 23), 1),
            new Order(2, "Product B", 20.99m, 20.99m, new DateTime(2026, 3, 02), 1),
            new Order(3, "Product C", 30.99m, 30.99m, new DateTime(2026, 2, 13), 2),
            new Order(4, "Product D", 40.99m, 40.99m, new DateTime(2026, 6, 17), 3),
            new Order(5, "Product E", 50.99m, 50.99m, new DateTime(2026, 4, 21), 4),
            new Order(6, "Product F", 60.99m, 60.99m, new DateTime(2026, 5, 09), 4),
        };


        public  Customer? GetById(int id) =>  _customers.FirstOrDefault(x => x.Id == id);

        public IEnumerable<Customer> Search(string query) => _customers.Where(x => x.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || x.Email.Contains(query, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<Order> GetOrdersByCustomerId(int customerId) => _orders.Where(x => x.CustomerId == customerId).ToList();
    }
}
