using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.UseCases.CreateProduct;
using ProductCatalog.Application.UseCases.GetAllProducts;
using ProductCatalog.Application.UseCases.GetProductById;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Services;

public class ProductService
{
    private readonly CreateProductHandler _createProductHandler;
    private readonly GetAllProductsHandler _getAllProductsHandler;
    private readonly GetProductByIdHandler _getProductByIdHandler;

    public ProductService(
        CreateProductHandler createProductHandler,
        GetAllProductsHandler getAllProductsHandler,
        GetProductByIdHandler getProductByIdHandler)
    {
        _createProductHandler = createProductHandler;
        _getAllProductsHandler = getAllProductsHandler;
        _getProductByIdHandler = getProductByIdHandler;
    }

    public Product Create(CreateProductRequest request)
    {
        return _createProductHandler.Handle(request);
    }

    public List<Product> GetAll()
    {
        return _getAllProductsHandler.Handle();
    }

    public Product? GetById(Guid id)
    {
        return _getProductByIdHandler.Handle(id);
    }
}