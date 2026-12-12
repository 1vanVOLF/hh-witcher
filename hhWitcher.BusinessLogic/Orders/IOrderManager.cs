using hhWitcher.BusinessLogic.Models;

namespace hhWitcher.BusinessLogic.Orders;

public interface IOrderManager
{
    Task<Guid> CreateOrderAsync(CreateOrderModel model, Guid customerId);
    Task<OrderModel?> GetOrderByIdAsync(Guid id);
    Task<IEnumerable<OrderModel>> GetOrdersAsync(OrderFilterModel filter);
}