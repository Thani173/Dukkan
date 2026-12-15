using Domain.Dukkan.Models;
using Domain.Dukkan.Models.OrderModule.OrderEnum;
using Domain.Dukkan.Models.Users;
using Domain.Dukkan.Models.PaymentModule;

namespace Domain.Dukkan.Models.OrderModule;

public class Order : BaseClass
{
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public Payment? Payment { get; set; }
}
