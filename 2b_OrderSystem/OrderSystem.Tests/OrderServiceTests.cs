using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OrderSystem.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderSystem.Tests
{
    [TestClass]
    public class OrderServiceTests
    {
        // Helper method to create a fresh in-memory database for each test
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new ApplicationDbContext(options);
            return context;
        }

        [TestMethod]
        public async Task AddProductToOrder_Should_AddNewItem_When_ProductIsNew()
        {
            // Arrange: Chuẩn bị dữ liệu
            var context = GetInMemoryDbContext();
            var productService = new OrderService(context);

            // Thêm dữ liệu giả vào DB in-memory
            context.Products.Add(new Product { Id = 1, Name = "Laptop" });
            context.Orders.Add(new Order { Id = 1 });
            await context.SaveChangesAsync();

            // Act: Gọi phương thức cần test
            await productService.AddProductToOrder(orderId: 1, productId: 1, quantity: 2);

            // Assert: Kiểm tra kết quả
            var order = await context.Orders.Include(o => o.OrderItems).FirstAsync(o => o.Id == 1);
            Assert.AreEqual(1, order.OrderItems.Count);
            Assert.AreEqual(2, order.OrderItems.First().Quantity);
        }

        [TestMethod]
        public async Task AddProductToOrder_Should_IncreaseQuantity_When_ProductExists()
        {
            // Arrange: Chuẩn bị dữ liệu với một sản phẩm đã có sẵn trong đơn hàng
            var context = GetInMemoryDbContext();
            var productService = new OrderService(context);

            context.Products.Add(new Product { Id = 1, Name = "Laptop" });
            context.Orders.Add(new Order
            {
                Id = 1,
                OrderItems = { new OrderItem { ProductId = 1, Quantity = 3 } }
            });
            await context.SaveChangesAsync();

            // Act: Gọi phương thức để thêm cùng một sản phẩm
            await productService.AddProductToOrder(orderId: 1, productId: 1, quantity: 2);

            // Assert: Kiểm tra số lượng đã được cộng dồn
            var order = await context.Orders.Include(o => o.OrderItems).FirstAsync(o => o.Id == 1);
            Assert.AreEqual(1, order.OrderItems.Count, "Chỉ nên có 1 dòng sản phẩm.");
            Assert.AreEqual(5, order.OrderItems.First().Quantity, "Số lượng phải là 3 + 2 = 5.");
        }
    }
}
