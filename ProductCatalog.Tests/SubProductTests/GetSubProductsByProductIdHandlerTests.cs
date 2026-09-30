using Moq;

using ProductCatalog.Application.Interfaces;
using ProductCatalog.Application.UseCases.GetSubProductsByProductId;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.SubProductTests;

public class GetSubProductsByProductIdHandlerTests
{
    // ============================================================
    // TESTE 1
    // Verifica se o Handler retorna os SubProducts
    // de um determinado Product.
    // ============================================================
    [Fact]
    public void Should_Return_SubProducts_When_Product_Has_SubProducts()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Criamos um Repository falso.
        var subProductRepositoryMock =
            new Mock<ISubProductRepository>();

        // Criamos um ProductId fictício.
        var productId = Guid.NewGuid();

        // Criamos alguns SubProducts fictícios.
        var subProducts = new List<SubProduct>
        {
            new SubProduct(
                "Mouse",
                productId,
                150m),

            new SubProduct(
                "Teclado",
                productId,
                200m)
        };

        // Configuramos o Repository para retornar
        // nossa lista de SubProducts.
        subProductRepositoryMock
            .Setup(x => x.GetByProductId(productId))
            .Returns(subProducts);

        // Criamos o Handler usando o Repository falso.
        var handler = new GetSubProductsByProductIdHandler(
            subProductRepositoryMock.Object);


        // ========================================================
        // ACT
        // ========================================================

        // Executamos o Handler passando o ProductId.
        var result = handler.Handle(productId);


        // ========================================================
        // ASSERT
        // ========================================================

        // Verifica se a lista foi retornada.
        Assert.NotNull(result);

        // Verifica se retornou exatamente 2 SubProducts.
        Assert.Equal(2, result.Count);

        // Verifica o primeiro SubProduct.
        Assert.Equal(
            "Mouse",
            result[0].Name);

        Assert.Equal(
            150m,
            result[0].PrecoAdicional);

        // Verifica o segundo SubProduct.
        Assert.Equal(
            "Teclado",
            result[1].Name);

        Assert.Equal(
            200m,
            result[1].PrecoAdicional);

        // Verifica se os SubProducts pertencem
        // ao Product correto.
        Assert.Equal(
            productId,
            result[0].ProductId);

        Assert.Equal(
            productId,
            result[1].ProductId);

        // Verifica se o Repository foi chamado
        // exatamente uma vez.
        subProductRepositoryMock.Verify(
            x => x.GetByProductId(productId),
            Times.Once);
    }


    // ============================================================
    // TESTE 2
    // Verifica se o Handler retorna uma lista vazia
    // quando o Product não possui SubProducts.
    // ============================================================
    [Fact]
    public void Should_Return_Empty_List_When_Product_Has_No_SubProducts()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Criamos um Repository falso.
        var subProductRepositoryMock =
            new Mock<ISubProductRepository>();

        // Criamos um ProductId fictício.
        var productId = Guid.NewGuid();

        // Configuramos o Repository para retornar
        // uma lista vazia.
        subProductRepositoryMock
            .Setup(x => x.GetByProductId(productId))
            .Returns(new List<SubProduct>());

        // Criamos o Handler usando o Repository falso.
        var handler = new GetSubProductsByProductIdHandler(
            subProductRepositoryMock.Object);


        // ========================================================
        // ACT
        // ========================================================

        var result = handler.Handle(productId);


        // ========================================================
        // ASSERT
        // ========================================================

        // Verifica se a lista foi retornada.
        Assert.NotNull(result);

        // Verifica se a lista está vazia.
        Assert.Empty(result);

        // Verifica se o Repository foi chamado
        // exatamente uma vez.
        subProductRepositoryMock.Verify(
            x => x.GetByProductId(productId),
            Times.Once);
    }
}