using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.Services;

namespace ProductCatalog.API.Controllers;

[ApiController]
[Route("subproducts")]
public class SubProductsController : ControllerBase
{
    private readonly SubProductService _subProductService;

    public SubProductsController(SubProductService subProductService)
    {
        _subProductService = subProductService;
    }

    [HttpPost]
    [Route("/products/{productId:guid}/subproducts")]
    public IActionResult Create(Guid productId, CreateSubProductRequest request)
    {
        request.ProductId = productId;

        var subProduct = _subProductService.Create(request);

        return Ok(subProduct);
    }

    [HttpGet]
    [Route("/products/{productId:guid}/subproducts")]
    public IActionResult GetByProductId(Guid productId)
    {
        var subProducts = _subProductService.GetByProductId(productId);

        return Ok(subProducts);
    }
}



