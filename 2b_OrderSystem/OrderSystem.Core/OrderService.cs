using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderSystem.Core
{
    public class OrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddProductToOrder(int orderId, int productId, int quantity)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) throw new ArgumentException("Order not found.");

            var product = await _context.Products.FindAsync(productId);
            if (product == null) throw new ArgumentException("Product not found.");

            var existingItem = order.OrderItems.FirstOrDefault(oi => oi.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                order.OrderItems.Add(new OrderItem { ProductId = productId, Quantity = quantity });
            }

            await _context.SaveChangesAsync();
        }
    }
}
