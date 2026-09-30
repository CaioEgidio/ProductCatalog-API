using Moq;

using ProductCatalog.Application.Interfaces;
using ProductCatalog.Application.UseCases.GetProductById;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.ProductTests;

public class GetProductByIdHandlerTests
{
    // ============================================================
    // TESTE 1
    // Verifica se o Handler retorna um produto
    // quando o produto existe.
    // ============================================================
    [Fact]
    public void Should_Return_Product_When_Product_Exists()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Criamos um Repository falso.
        var productRepositoryMock = new Mock<IProductRepository>();

        // Criamos um produto fictício.
        var product = new Product(
            "Notebook",
            "Notebook gamer",
            3500m,
            Guid.NewGuid());

        // Configuramos o Repository para retornar
        // esse produto quando receber o ID dele.
        productRepositoryMock
            .Setup(x => x.GetById(product.Id))
            .Returns(product);

        // Criamos o Handler usando o Repository falso.
        var handler = new GetProductByIdHandler(
            productRepositoryMock.Object);


        // ========================================================
        // ACT
        // ========================================================

        // Executamos o Handler passando o ID do produto.
        var result = handler.Handle(product.Id);


        // ========================================================
        // ASSERT
        // ========================================================

        // Verifica se um produto foi retornado.
        Assert.NotNull(result);

        // Verifica se o ID está correto.
        Assert.Equal(product.Id, result.Id);

        // Verifica se o nome está correto.
        Assert.Equal(product.Nome, result.Nome);

        // Verifica se a descrição está correta.
        Assert.Equal(product.Descricao, result.Descricao);

        // Verifica se o preço está correto.
        Assert.Equal(product.Preco, result.Preco);

        // Verifica se o UserId está correto.
        Assert.Equal(product.UserId, result.UserId);

        // Verifica se o Repository.GetById()
        // foi chamado exatamente uma vez.
        productRepositoryMock.Verify(
            x => x.GetById(product.Id),
            Times.Once);
    }


    // ============================================================
    // TESTE 2
    // Verifica se o Handler retorna null quando
    // o produto não existe.
    // ============================================================
    [Fact]
    public void Should_Return_Null_When_Product_Does_Not_Exist()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Criamos um Repository falso.
        var productRepositoryMock = new Mock<IProductRepository>();

        // Criamos um ID de produto que não existe.
        var productId = Guid.NewGuid();

        // Configuramos o Repository para retornar null.
        // Isso representa um produto inexistente.
        productRepositoryMock
            .Setup(x => x.GetById(productId))
            .Returns((Product?)null);

        // Criamos o Handler usando o Repository falso.
        var handler = new GetProductByIdHandler(
            productRepositoryMock.Object);


        // ========================================================
        // ACT
        // ========================================================

        // Executamos o Handler.
        var result = handler.Handle(productId);


        // ========================================================
        // ASSERT
        // ========================================================

        // Verifica se o resultado realmente é null.
        Assert.Null(result);

        // Verifica se o Repository.GetById()
        // foi chamado exatamente uma vez.
        productRepositoryMock.Verify(
            x => x.GetById(productId),
            Times.Once);
    }
}