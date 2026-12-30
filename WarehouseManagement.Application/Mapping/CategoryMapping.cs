using WarehouseManagement.Application.DTO;
using WarehouseManagement.Domain.Entities.Catalog;

namespace WarehouseManagement.Application.Mapping;

internal static class CategoryMapping
{
    internal static CategoryDto ToDto(this Category c) => new(
        PublicId: c.PublicId,
        Name: c.Name
    );
}
