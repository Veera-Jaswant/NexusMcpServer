using System;
using System.Collections.Generic;
using System.Text;

namespace NexusMcpServer.Data
{
    public record Order(int Id, string Product, decimal Price, decimal Total, DateTime Data, int CustomerId);
}
