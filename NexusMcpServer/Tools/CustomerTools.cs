using ModelContextProtocol.Server;
using NexusMcpServer.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace NexusMcpServer.Tools
{
    [McpServerToolType]
    public class CustomerTools(CustomerRespository customerRespository)
    {
        [McpServerTool, Description("Get single customer by their unique id. Return null if not found")]
        public Customer? GetCustomerById([Description("The Unique Id of the customer")] int id) => customerRespository.GetById(id);

        [McpServerTool, Description("Search for customers bybtheir name or email. Returns list of customers or null if not found")]
        public IEnumerable<Customer> SearchCustomerByNameOrEmail([Description("Customer name or their email")] string query) => customerRespository.Search(query);

        [McpServerTool, Description("Get customer orders by their unique id. Returns list of orders or null if not found")]
        public IEnumerable<Order> GetOrdersByCustomerId([Description("The unique id og the customer")] int custometId) => customerRespository.GetOrdersByCustomerId(custometId);

    }
}
