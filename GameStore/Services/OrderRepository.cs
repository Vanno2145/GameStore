using Microsoft.EntityFrameworkCore;

public class OrderRepository : IOrder
{
    private readonly ApplicationContext _context;

    public OrderRepository(ApplicationContext context)
    {
        _context = context;
    }

    public IEnumerable<Order> GetAllOrders()
    {
        return _context.Orders.Include(e => e.Lines).ThenInclude(e => e.Product).ThenInclude(p => p.Category);
    }

    public Order GetOrder(int id)
    {
        return _context.Orders.Include(e => e.Lines).ThenInclude(e => e.Product).ThenInclude(p => p.Category).FirstOrDefault(e => e.Id == id);
    }

    public void AddOrder(Order order)
    {
        _context.Orders.Add(order);
        _context.SaveChanges();
    }

    public void DeleteOrder(Order order)
    {
        _context.Orders.Remove(order);
        _context.SaveChanges();
    }

    public void UpdateOrder(Order order)
    {
        _context.Orders.Update(order);
        _context.SaveChanges();
    }
}