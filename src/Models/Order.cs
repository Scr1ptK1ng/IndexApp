using System;
using System.Collections.Generic;

namespace IndexApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public decimal Total { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
