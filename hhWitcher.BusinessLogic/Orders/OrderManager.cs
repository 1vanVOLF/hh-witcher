using AutoMapper;
using Microsoft.EntityFrameworkCore;
using hhWitcher.Core.Data;
using hhWitcher.Core.Entities;
using hhWitcher.BusinessLogic.Models;

namespace hhWitcher.BusinessLogic.Orders;

public class OrderManager : IOrderManager
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public OrderManager(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Guid> CreateOrderAsync(CreateOrderModel model, Guid customerId)
    {
        var order = _mapper.Map<Order>(model);
        order.CustomerId = customerId;
        order.Status = "На модерации";

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();

        return order.Id;
    }

    public async Task<OrderModel?> GetOrderByIdAsync(Guid id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Executor)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return null;

        return _mapper.Map<OrderModel>(order);
    }

    public async Task<IEnumerable<OrderModel>> GetOrdersAsync(OrderFilterModel filter)
    {
        IQueryable<Order> query = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Executor);

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            query = query.Where(o => o.Title.Contains(filter.SearchText) || o.Description.Contains(filter.SearchText));
        }
        if (filter.MinPrice.HasValue)
        {
            query = query.Where(o => o.Price >= filter.MinPrice.Value);
        }
        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(o => o.Price <= filter.MaxPrice.Value);
        }
        if (!string.IsNullOrWhiteSpace(filter.Location))
        {
            query = query.Where(o => o.Location.Contains(filter.Location));
        }

        var orders = await query.ToListAsync();
        return _mapper.Map<IEnumerable<OrderModel>>(orders);
    }
}