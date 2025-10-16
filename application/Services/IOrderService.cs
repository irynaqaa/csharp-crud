using System.Threading.Tasks;
using MyApp.Models;

namespace MyApp.Services
{
    public interface IOrderService
    {
        Task<Result> CreateOrderAsync(OrderDto orderDto);
        Task<Order> GetOrderByIdAsync(int id);
        Task<Result> UpdateOrderAsync(int id, OrderDto orderDto);
        Task<Result> DeleteOrderAsync(int id);
    }
}