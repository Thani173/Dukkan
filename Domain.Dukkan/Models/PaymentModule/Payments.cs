using Domain.Dukkan.Models;
using Domain.Dukkan.Models.OrderModule;
using Domain.Dukkan.Models.PaymentModule.PaymentEnum;

namespace Domain.Dukkan.Models.PaymentModule;

public class Payment : BaseClass
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }
}
