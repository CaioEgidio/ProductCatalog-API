using FluentValidation;
using FluentValidation.Results;
using Moq;

using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Application.UseCases.CreateProduct;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.ProductTests;

public class CreateProductHandlerTests
{
    // ============================================================
    // TESTE 1
    // Verifica se um produto válido é criado corretamente.
    // ============================================================
    [Fact]
    public void Should_Create_Product_When_Data_Is_Valid()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        var productRepositoryMock = new Mock<IProductRepository>();

        var userRepositoryMock = new Mock<IUserRepository>();

        var validatorMock = new Mock<IValidator<CreateProductRequest>>();

        // Faz o Validator dizer que os dados são válidos.
        validatorMock
            .Setup(x => x.Validate(It.IsAny<CreateProductRequest>()))
            .Returns(new ValidationResult());

        // Criamos um usuário existente.
        var user = new User(
            "Caio",
            "caio@email.com");

        // Faz o UserRepository fingir que encontrou o usuário.
        userRepositoryMock
            .Setup(x => x.GetById(user.Id))
            .Returns(user);

        // Criamos o Handler usando os mocks.
        var handler = new CreateProductHandler(
            productRepositoryMock.Object,
            userRepositoryMock.Object,
            validatorMock.Object);

        var request = new CreateProductRequest
        {
            Nome = "Notebook",
            Descricao = "Notebook gamer",
            Preco = 3500m,
            UserId = user.Id
        };


        // ========================================================
        // ACT
        // ========================================================

        var result = handler.Handle(request);


        // ========================================================
        // ASSERT
        // ========================================================

        Assert.NotNull(result);

        Assert.Equal(request.Nome, result.Nome);

        Assert.Equal(request.Descricao, result.Descricao);

        Assert.Equal(request.Preco, result.Preco);

        Assert.Equal(request.UserId, result.UserId);

        // O produto deve ter sido salvo.
        productRepositoryMock.Verify(
            x => x.Add(It.IsAny<Product>()),
            Times.Once);
    }


    // ============================================================
    // TESTE 2
    // Verifica se o produto é rejeitado quando os dados são inválidos.
    // ============================================================
    [Fact]
    public void Should_Throw_Exception_When_Product_Data_Is_Invalid()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        var productRepositoryMock = new Mock<IProductRepository>();

        var userRepositoryMock = new Mock<IUserRepository>();

        var validatorMock = new Mock<IValidator<CreateProductRequest>>();

        // Criamos um resultado de validação inválido.
        var validationResult = new ValidationResult(
            new[]
            {
                new ValidationFailure(
                    "Preco",
                    "O preço deve ser maior que zero.")
            });

        // Fazemos o Validator retornar a validação inválida.
        validatorMock
            .Setup(x => x.Validate(It.IsAny<CreateProductRequest>()))
            .Returns(validationResult);

        var handler = new CreateProductHandler(
            productRepositoryMock.Object,
            userRepositoryMock.Object,
            validatorMock.Object);

        var request = new CreateProductRequest
        {
            Nome = "Notebook",
            Descricao = "Notebook gamer",
            Preco = 0m,
            UserId = Guid.NewGuid()
        };


        // ========================================================
        // ACT + ASSERT
        // ========================================================

        Assert.Throws<ArgumentException>(
            () => handler.Handle(request));


        // O produto inválido NÃO pode ser salvo.
        productRepositoryMock.Verify(
            x => x.Add(It.IsAny<Product>()),
            Times.Never);
    }


    // ============================================================
    // TESTE 3
    // Verifica se o produto é rejeitado quando o usuário
    // informado não existe.
    // ============================================================
    [Fact]
    public void Should_Throw_Exception_When_User_Does_Not_Exist()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Repository falso de produtos.
        var productRepositoryMock = new Mock<IProductRepository>();

        // Repository falso de usuários.
        var userRepositoryMock = new Mock<IUserRepository>();

        // Validator falso.
        var validatorMock = new Mock<IValidator<CreateProductRequest>>();

        // Fazemos o Validator dizer que os dados são válidos.
        validatorMock
            .Setup(x => x.Validate(It.IsAny<CreateProductRequest>()))
            .Returns(new ValidationResult());

        // Criamos um UserId que NÃO existe.
        var userId = Guid.NewGuid();

        // Configuramos o UserRepository para retornar null.
        // Isso representa um usuário inexistente.
        userRepositoryMock
            .Setup(x => x.GetById(userId))
            .Returns((User?)null);

        // Criamos o Handler usando os mocks.
        var handler = new CreateProductHandler(
            productRepositoryMock.Object,
            userRepositoryMock.Object,
            validatorMock.Object);

        // Criamos um produto tentando usar
        // um usuário que não existe.
        var request = new CreateProductRequest
        {
            Nome = "Notebook",
            Descricao = "Notebook gamer",
            Preco = 3500m,
            UserId = userId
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

        // O produto NÃO pode ser salvo porque
        // o usuário não existe.
        productRepositoryMock.Verify(
            x => x.Add(It.IsAny<Product>()),
            Times.Never);
    }
}