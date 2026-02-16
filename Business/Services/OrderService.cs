using Data.Context;
using Data.DTOs;
using Data.Entities;
using Data.Migrations;
using Data.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Business.Services
{
    public enum OrderCreationStatus{
        Success,
        Failure
    }

    public enum OrderItemAddStatus
    {
        Success, Failure 
    }
    public struct OrderRequest
    {
        public int CustomerId {  get; set; }
        public int PaymentMethodId { get; set; }
        public Address ShippingAddress { get; set; }        
    }

    public struct OrderItemRequest
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public uint Quantity { get; set; }
    }

    public struct OrderInvoiceData
    {

    }

    public struct OrderRecieptData
    {

    }
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;
        private readonly OrderItemRepository _orderItemRepository;
        private readonly ProductRepository _productRepository;
        private readonly ILogger? _logger = null;
        private readonly AppDbContext _appDbContext;
        public OrderService(AppDbContext context, bool enableLogging = false)
        {
            _appDbContext = context;

            _orderItemRepository = new OrderItemRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<OrderItemRepository>() : null
            );

            _orderRepository = new OrderRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<OrderRepository>() : null
            );

            _productRepository = new ProductRepository(
                context,
                enableLogging ? AppDbContext.AppContextLoggerFactory.CreateLogger<ProductRepository>() : null
            );

            if (enableLogging)
                _logger = AppDbContext.AppContextLoggerFactory.CreateLogger<OrderService>();
            _logger?.LogInformation($"[SERVICE][ORDER] OrderService created. Logging enabled: {enableLogging}");
        }

        public OrderCreationStatus CreateNewOrder(OrderRequest orderReq, out int orderID)
        {
            try
            {
                _logger?.LogInformation($"[SERVICE][ORDER] Creating new order for CustomerId: {orderReq.CustomerId} with PaymentMethodId: {orderReq.PaymentMethodId}");
                // create sql parameters
                SqlParameter orderDate = new SqlParameter("@OrderDate", DateTime.Now);
                SqlParameter paymentMethod = new SqlParameter("@PaymentMethodId", orderReq.PaymentMethodId);
                SqlParameter customerId = new SqlParameter("@CustomerId", orderReq.CustomerId);
                SqlParameter orderStatus = new SqlParameter("@OrderState", OrderStatus.Pending);
                SqlParameter street = new SqlParameter("@Street", orderReq.ShippingAddress.Street);
                SqlParameter city = new SqlParameter("@City", orderReq.ShippingAddress.City);
                SqlParameter state = new SqlParameter("@State", orderReq.ShippingAddress.State);
                SqlParameter zipCode = new SqlParameter("@ZipCode", orderReq.ShippingAddress.ZipCode);

                _logger?.LogDebug($"[SERVICE][ORDER] Executing stored procedure sp_CreateOrder with parameters: {orderReq.CustomerId}, {orderReq.PaymentMethodId}, {OrderStatus.Pending}");

                var orders = _appDbContext.Set<OrderCreated>().FromSqlRaw("EXEC dbo.sp_CreateOrder @OrderDate, @PaymentMethodId, @CustomerId, @OrderState, @Street, @City, @State, @ZipCode",
                    orderDate,
                    paymentMethod,
                    customerId,
                    orderStatus,
                    street,
                    city,
                    state,
                    zipCode)
                    .AsEnumerable()
                    .FirstOrDefault();

                if (orders == null)
                {
                _logger?.LogWarning($"[SERVICE][ORDER] sp_CreateOrder returned no result.");
                    orderID = -1;
                    return OrderCreationStatus.Failure;
                }

                #region Can be optimized
                orderID = orders.OrderId;
                // assign shipping cost
                var order = _appDbContext.Orders.Find(orderID);
                if(order != null)
                {
                    order.ShippingCostId = _appDbContext.ShippingCosts.Where(c => c.State == order.ShippingAddress.State)
                                                    .FirstOrDefault()?.Id;
                    _appDbContext.Orders.Update(order);
                }
                #endregion

                _logger?.LogInformation($"[SERVICE][ORDER] Order created with OrderId: {orderID}");

                return OrderCreationStatus.Success;
            }
            catch (Exception ex)
            {
                orderID = -1;
                _logger?.LogError(ex, $"[SERVICE][ORDER] Exception while creating new order for CustomerId: {orderReq.CustomerId}");
                Console.WriteLine(ex);
                return OrderCreationStatus.Failure;
            }
        }

        public OrderItemAddStatus AddOrderItem(OrderItemRequest orderItemReq)
        {
            // validate the order item parameters
            _logger?.LogInformation($"[SERVICE][ORDER] Adding order item. OrderId: {orderItemReq.OrderId}, ProductId: {orderItemReq.ProductId}, Quantity: {orderItemReq.Quantity}");
            if(!ValidateItem(orderItemReq))
            {
                _logger?.LogWarning($"[SERVICE][ORDER] Validation failed while adding order item. OrderId: {orderItemReq.OrderId}, ProductId: {orderItemReq.ProductId}");
                return OrderItemAddStatus.Failure;
            }


            OrderItem oi = new OrderItem()
            {
                OrderId = orderItemReq.OrderId,
                ProductId = orderItemReq.ProductId,
                Quantity = orderItemReq.Quantity
            };

            _orderItemRepository.Add(oi);

            _logger?.LogInformation($"[SERVICE][ORDER] Order item added. OrderId: {oi.OrderId}, ProductId: {oi.ProductId}, Quantity: {oi.Quantity}");

            return OrderItemAddStatus.Success;
        }

        public OrderItemAddStatus AddOrderItemList(OrderItemRequest[] orderItemRequests)
        {
            _logger?.LogInformation($"[SERVICE][ORDER] Adding list of {orderItemRequests?.Length ?? 0} order items");
            foreach(var oi in orderItemRequests)
            {
                if (oi.Quantity <= 0)
                {
                    _logger?.LogWarning($"[SERVICE][ORDER] Invalid quantity for OrderId: {oi.OrderId}, ProductId: {oi.ProductId}, Quantity: {oi.Quantity}");
                    return OrderItemAddStatus.Failure;
                }
            }

            var uniqueOrders = orderItemRequests.Select(o => o.OrderId).Distinct();
            foreach (var o in uniqueOrders)
            {
                if (_orderRepository.Get(o) == null)
                {
                    _logger?.LogWarning($"[SERVICE][ORDER] Order not found when adding items. OrderId: {o}");
                    return OrderItemAddStatus.Failure;
                }
            }

            var uniqueProducts = orderItemRequests.Select(o => o.ProductId).Distinct();
            foreach (var p in uniqueProducts)
            {
                if (_productRepository.Get(p) == null)
                {
                    _logger?.LogWarning($"[SERVICE][ORDER] Product not found when adding items. ProductId: {p}");
                    return OrderItemAddStatus.Failure;
                }
            }

            List<OrderItem> items = new List<OrderItem>();
            foreach (var oi in orderItemRequests)
            {
                items.Add(new OrderItem()
                {
                    OrderId = oi.OrderId,
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity
                });
            }

            _orderItemRepository.AddRange(items);
            _logger?.LogInformation($"[SERVICE][ORDER] Added {items.Count} order items");

            return OrderItemAddStatus.Success;
        }

        public void changeOrderStatus(int orderId, OrderStatus newStatus)
        {
            var order = _orderRepository.Get(orderId);
            if (order == null)
            {
                _logger?.LogCritical($"[SERVICE][ORDER] Couldn't find the order of id: {orderId}");
                return;
            }
                
            // can't change the order status if it's out of the store.
            if(order.OrderStatus != OrderStatus.Delivered)
            {
                _logger?.LogInformation($"[SERVICE][ORDER] Changing order {orderId} status from {order.OrderStatus} to {newStatus}");
                order.OrderStatus = newStatus;
                _orderRepository.Update(order);

                // if canceled (re add the items to the stock)
                if (newStatus == OrderStatus.Cancelled)
                {
                    // get items with products
                    var items = _appDbContext.OrderItems.Include(i => i.Product) 
                                            .Where(i => i.OrderId == orderId);
                    foreach (var item in items)
                    {
                        if(item.Product != null)
                        {
                            item.Product.StockQuantity += item.Quantity;
                        }
                    }

                    _appDbContext.OrderItems.UpdateRange(items);
                }
                // if processing (sub items from stock)
                else if (newStatus == OrderStatus.Processing)
                {
                    // get items with products
                    var items = _appDbContext.OrderItems.Include(i => i.Product)
                                            .Where(i => i.OrderId == orderId);
                    foreach (var item in items)
                    {
                        if (item.Product != null)
                        {
                            item.Product.StockQuantity -= item.Quantity;
                        }
                    }

                    _appDbContext.OrderItems.UpdateRange(items);
                }

            }
            else
            {
                _logger?.LogWarning($"[SERVICE][ORDER] Can't change order status if it's out of the store. OrderId: {orderId}");
            }
        }

        private bool ValidateItem(OrderItemRequest orderItemReq)
        {
            // validate the order item parameters
            if (orderItemReq.Quantity <= 0 ||
                _orderRepository.Get(orderItemReq.OrderId) == null ||
                _productRepository.Get(orderItemReq.ProductId) == null)
            {
                _logger?.LogDebug($"[SERVICE][ORDER] ValidateItem failed for OrderId: {orderItemReq.OrderId}, ProductId: {orderItemReq.ProductId}, Quantity: {orderItemReq.Quantity}");
                return false;
            }

            _logger?.LogDebug($"[SERVICE][ORDER] ValidateItem succeeded for OrderId: {orderItemReq.OrderId}, ProductId: {orderItemReq.ProductId}");

            return true;
        }

        public decimal CalculateShippingCost(Address userAddress)
        {
            var shippingCost = _appDbContext.ShippingCosts
                                    .Where(s => s.State == userAddress.State)
                                    .FirstOrDefault();

            return shippingCost != null ? shippingCost.Cost : 0m;
        }

        public List<string> GetAllStates()
        {
            var shippingStates = _appDbContext.ShippingCosts
                                    .Select(s => s.State)
                                    .ToList();

            return shippingStates;
        }

        public OrderInvoiceData GenerateAndGetInvoice()
        {
            throw new NotImplementedException();
        }

        public OrderRecieptData GenerateAndGetReciept()
        {
            throw new NotImplementedException();
        }
    }
}
