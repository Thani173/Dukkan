using Domain.Dukkan.Models;
using Domain.Dukkan.Models.ProductModule;

namespace Domain.Dukkan.Models.OrderModule;

public class OrderItem : BaseClass
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
