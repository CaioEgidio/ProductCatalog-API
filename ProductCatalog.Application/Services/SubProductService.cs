using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.UseCases.CreateSubProduct;
using ProductCatalog.Application.UseCases.GetSubProductsByProductId;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Services
{
    public class SubProductService
    {
        private readonly CreateSubProductHandler _createSubProductHandler;
        private readonly GetSubProductsByProductIdHandler _getSubProductsByProductIdHandler;

    public SubProductService(CreateSubProductHandler createSubProductHandler,GetSubProductsByProductIdHandler getSubProductsByProductIdHandler)
        {
        _createSubProductHandler = createSubProductHandler;
        _getSubProductsByProductIdHandler = getSubProductsByProductIdHandler;
        }

    public SubProduct Create(CreateSubProductRequest request)
        {
            return _createSubProductHandler.Handle(request);
        }

    public List<SubProduct> GetByProductId(Guid productId)
        {
            return _getSubProductsByProductIdHandler.Handle(productId);
        }
    }
}
