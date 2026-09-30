using FluentValidation;
using FluentValidation.Results;
using Moq;

using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Application.UseCases.CreateSubProduct;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.SubProductTests;

public class CreateSubProductHandlerTests
{
    // ============================================================
    // TESTE 1
    // Verifica se um SubProduct válido é criado corretamente.
    // ============================================================
    [Fact]
    public void Should_Create_SubProduct_When_Data_Is_Valid()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        var subProductRepositoryMock =
            new Mock<ISubProductRepository>();

        var productRepositoryMock =
            new Mock<IProductRepository>();

        var validatorMock =
            new Mock<IValidator<CreateSubProductRequest>>();

        // Fazemos o Validator dizer que os dados são válidos.
        validatorMock
            .Setup(x => x.Validate(It.IsAny<CreateSubProductRequest>()))
            .Returns(new ValidationResult());

        // Criamos um Product existente.
        var product = new Product(
            "Notebook",
            "Notebook gamer",
            3500m,
            Guid.NewGuid());

        // Fazemos o ProductRepository fingir
        // que encontrou o produto.
        productRepositoryMock
            .Setup(x => x.GetById(product.Id))
            .Returns(product);

        // Criamos o Handler usando os mocks.
        var handler = new CreateSubProductHandler(
            subProductRepositoryMock.Object,
            productRepositoryMock.Object,
            validatorMock.Object);

        // Criamos os dados do SubProduct.
        var request = new CreateSubProductRequest
        {
            Name = "Mouse",
            ProductId = product.Id,
            PrecoAdicional = 150m
        };


        // ========================================================
        // ACT
        // ========================================================

        var result = handler.Handle(request);


        // ========================================================
        // ASSERT
        // ========================================================

        Assert.NotNull(result);

        Assert.Equal(request.Name, result.Name);

        Assert.Equal(request.ProductId, result.ProductId);

        Assert.Equal(
            request.PrecoAdicional,
            result.PrecoAdicional);

        // O SubProduct deve ter sido salvo.
        subProductRepositoryMock.Verify(
            x => x.Add(It.IsAny<SubProduct>()),
            Times.Once);
    }


    // ============================================================
    // TESTE 2
    // Verifica se o SubProduct é rejeitado quando
    // o preço adicional é inválido.
    // ============================================================
    [Fact]
    public void Should_Throw_Exception_When_SubProduct_Data_Is_Invalid()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        var subProductRepositoryMock =
            new Mock<ISubProductRepository>();

        var productRepositoryMock =
            new Mock<IProductRepository>();

        var validatorMock =
            new Mock<IValidator<CreateSubProductRequest>>();

        // Criamos uma validação inválida.
        var validationResult = new ValidationResult(
            new[]
            {
                new ValidationFailure(
                    "PrecoAdicional",
                    "O preço adicional não pode ser negativo.")
            });

        // Fazemos o Validator retornar a validação inválida.
        validatorMock
            .Setup(x => x.Validate(It.IsAny<CreateSubProductRequest>()))
            .Returns(validationResult);

        // Criamos o Handler usando os mocks.
        var handler = new CreateSubProductHandler(
            subProductRepositoryMock.Object,
            productRepositoryMock.Object,
            validatorMock.Object);

        // Criamos um SubProduct com preço negativo.
        var request = new CreateSubProductRequest
        {
            Name = "Mouse",
            ProductId = Guid.NewGuid(),
            PrecoAdicional = -50m
        };


        // ========================================================
        // ACT + ASSERT
        // ========================================================

        Assert.Throws<ArgumentException>(
            () => handler.Handle(request));


        // ========================================================
        // ASSERT
        // ========================================================

        // O SubProduct inválido NÃO pode ser salvo.
        subProductRepositoryMock.Verify(
            x => x.Add(It.IsAny<SubProduct>()),
            Times.Never);
    }


    // ============================================================
    // TESTE 3
    // Verifica se o SubProduct é rejeitado quando
    // o Product informado não existe.
    // ============================================================
    [Fact]
    public void Should_Throw_Exception_When_Product_Does_Not_Exist()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Repository falso de SubProducts.
        var subProductRepositoryMock =
            new Mock<ISubProductRepository>();

        // Repository falso de Products.
        var productRepositoryMock =
            new Mock<IProductRepository>();

        // Validator falso.
        var validatorMock =
            new Mock<IValidator<CreateSubProductRequest>>();

        // Fazemos o Validator dizer que os dados são válidos.
        validatorMock
            .Setup(x => x.Validate(It.IsAny<CreateSubProductRequest>()))
            .Returns(new ValidationResult());

        // Criamos um ID de Product que não existe.
        var productId = Guid.NewGuid();

        // Configuramos o ProductRepository para retornar null.
        // Isso representa um Product inexistente.
        productRepositoryMock
            .Setup(x => x.GetById(productId))
            .Returns((Product?)null);

        // Criamos o Handler usando os mocks.
        var handler = new CreateSubProductHandler(
            subProductRepositoryMock.Object,
            productRepositoryMock.Object,
            validatorMock.Object);

        // Tentamos criar um SubProduct usando
        // um Product que não existe.
        var request = new CreateSubProductRequest
        {
            Name = "Mouse",
            ProductId = productId,
            PrecoAdicional = 150m
        };


        // ========================================================
        // ACT + ASSERT
        // ========================================================

        // Esperamos que o Handler lance uma ArgumentException.
        Assert.Throws<ArgumentException>(
            () => handler.Handle(request));


        // ========================================================
        // ASSERT
        // ========================================================

        // O SubProduct NÃO pode ser salvo porque
        // o Product não existe.
        subProductRepositoryMock.Verify(
            x => x.Add(It.IsAny<SubProduct>()),
            Times.Never);
    }
}