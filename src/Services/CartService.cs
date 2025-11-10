using System.Collections.Generic;
using System.Linq;
using IndexApp.Models;

namespace IndexApp.Services
{
    // Very small in-memory cart for the running application (not persisted)
    public static class CartService
    {
        private static readonly List<(Product Product, int Quantity)> items = new List<(Product, int)>();

        public static IReadOnlyList<(Product Product, int Quantity)> Items => items.AsReadOnly();

        public static void Add(Product product, int quantity = 1)
        {
            var idx = items.FindIndex(i => i.Product.Id == product.Id);
            if (idx >= 0)
            {
                var existing = items[idx];
                items[idx] = (existing.Product, existing.Quantity + quantity);
            }
            else
            {
                items.Add((product, quantity));
            }
        }

        public static void Remove(Product product)
        {
            items.RemoveAll(i => i.Product.Id == product.Id);
        }

        public static void Clear() => items.Clear();

        public static decimal Total() => items.Sum(i => i.Product.Price * i.Quantity);
    }
}
