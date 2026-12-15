using Application.Dukkan.Dtos;
using Domain.Dukkan.Models.ProductModule;

namespace Application.Dukkan.Mappings;

public static class ProductMappings
{
    public static ProductDto ToDto(this Product p) => new(
        p.Id,
        p.Name,
        p.Description,
        p.Price,
        p.StockQuantity,
        p.Category.Name);
}
