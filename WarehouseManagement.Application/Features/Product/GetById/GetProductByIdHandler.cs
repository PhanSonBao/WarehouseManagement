using MediatR;
using WarehouseManagement.Application.Common.Exceptions;
using WarehouseManagement.Application.DTO;
using WarehouseManagement.Application.Mapping;
using WarehouseManagement.Domain.Interfaces;

namespace WarehouseManagement.Application.Features.Product.GetById;

public class GetProductByIdHandler(IProductRepository productRepository) : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    // 1. Create private readonly field for IProductRepository
    private readonly IProductRepository _productRepository = productRepository;

    public async Task<ProductDto> Handle(GetProductByIdQuery query, CancellationToken ct)
    {
        var product = await _productRepository.GetByPublicIdAsync(query.PublicId, ct);
        if (product == null)
        {
            throw new NotFoundException(nameof(Product), query.PublicId);
        }

        // Return dto - Already Mapping
        return product.ToDto();
    }
}
