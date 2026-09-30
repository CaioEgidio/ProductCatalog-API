using Moq;

using ProductCatalog.Application.Interfaces;
using ProductCatalog.Application.UseCases.GetAllProducts;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.ProductTests;

public class GetAllProductsHandlerTests
{
    // ============================================================
    // TESTE 1
    // Verifica se o Handler retorna todos os produtos
    // encontrados pelo Repository.
    // ============================================================
    [Fact]
    public void Should_Return_All_Products()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Criamos um Repository falso.
        var productRepositoryMock = new Mock<IProductRepository>();

        // Criamos alguns produtos fictícios.
        var products = new List<Product>
        {
            new Product(
                "Notebook",
                "Notebook gamer",
                3500m,
                Guid.NewGuid()),

            new Product(
                "Celular",
                "Smartphone",
                2000m,
                Guid.NewGuid())
        };

        // Configuramos o Repository para retornar
        // nossa lista de produtos.
        productRepositoryMock
            .Setup(x => x.GetAll())
            .Returns(products);

        // Criamos o Handler usando o Repository falso.
        var handler = new GetAllProductsHandler(
            productRepositoryMock.Object);


        // ========================================================
        // ACT
        // ========================================================

        // Executamos o Handler.
        var result = handler.Handle();


        // ========================================================
        // ASSERT
        // ========================================================

        // Verifica se a lista foi retornada.
        Assert.NotNull(result);

        // Verifica se retornou exatamente 2 produtos.
        Assert.Equal(2, result.Count);

        // Verifica o nome do primeiro produto.
        Assert.Equal(
            "Notebook",
            result[0].Nome);

        // Verifica o preço do primeiro produto.
        Assert.Equal(
            3500m,
            result[0].Preco);

        // Verifica o nome do segundo produto.
        Assert.Equal(
            "Celular",
            result[1].Nome);

        // Verifica o preço do segundo produto.
        Assert.Equal(
            2000m,
            result[1].Preco);

        // Verifica se o Repository.GetAll()
        // foi chamado exatamente uma vez.
        productRepositoryMock.Verify(
            x => x.GetAll(),
            Times.Once);
    }
}