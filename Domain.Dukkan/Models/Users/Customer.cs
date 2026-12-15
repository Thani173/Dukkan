using Domain.Dukkan.Models;
using Domain.Dukkan.Models.OrderModule;

namespace Domain.Dukkan.Models.Users;

public class Customer : BaseClass
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
