// FluentValidation
using FluentValidation;
using FluentValidation.Results;

// Moq permite criar objetos falsos para os testes
using Moq;

using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Application.UseCases.CreateUser;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.UserTests;

public class CreateUserHandlerTests
{
    // ============================================================
    // TESTE 1
    // Verifica se um usuário válido é criado corretamente.
    // ============================================================
    [Fact]
    public void Should_Create_User_When_Data_Is_Valid()
    {
        // ========================================================
        // ARRANGE
        // Preparamos tudo que o teste precisa.
        // ========================================================

        // Cria um Repository falso.
        // O teste não vai acessar o PostgreSQL.
        var userRepositoryMock = new Mock<IUserRepository>();

        // Cria um Validator falso.
        var validatorMock = new Mock<IValidator<CreateUserRequest>>();

        // Configura o Validator para dizer que os dados são válidos.
        validatorMock
            .Setup(x => x.Validate(It.IsAny<CreateUserRequest>()))
            .Returns(new ValidationResult());

        // Configura o Repository para dizer que não existe
        // nenhum usuário com o e-mail informado.
        userRepositoryMock
            .Setup(x => x.GetByEmail(It.IsAny<string>()))
            .Returns((User?)null);

        // Criamos o Handler que queremos testar.
        // Passamos os mocks em vez dos objetos reais.
        var handler = new CreateUserHandler(
            userRepositoryMock.Object,
            validatorMock.Object);

        // Criamos os dados que serão enviados para o Handler.
        var request = new CreateUserRequest
        {
            Nome = "Caio",
            Email = "caio@email.com"
        };


        // ========================================================
        // ACT
        // Executamos o código que queremos testar.
        // ========================================================

        var result = handler.Handle(request);


        // ========================================================
        // ASSERT
        // Verificamos se o resultado foi o esperado.
        // ========================================================

        // Verifica se um usuário foi retornado.
        Assert.NotNull(result);

        // Verifica se o nome foi criado corretamente.
        Assert.Equal(request.Nome, result.Nome);

        // Verifica se o e-mail foi criado corretamente.
        Assert.Equal(request.Email, result.Email);

        // Verifica se o Repository.Add() foi chamado
        // exatamente uma vez.
        userRepositoryMock.Verify(
            x => x.Add(It.IsAny<User>()),
            Times.Once);
    }


    // ============================================================
    // TESTE 2
    // Verifica se o sistema impede e-mail duplicado.
    // ============================================================
    [Fact]
    public void Should_Throw_Exception_When_Email_Already_Exists()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Cria um Repository falso.
        var userRepositoryMock = new Mock<IUserRepository>();

        // Cria um Validator falso.
        var validatorMock = new Mock<IValidator<CreateUserRequest>>();

        // Faz o Validator informar que os dados são válidos.
        validatorMock
            .Setup(x => x.Validate(It.IsAny<CreateUserRequest>()))
            .Returns(new ValidationResult());

        // Criamos um usuário que já existe.
        var existingUser = new User(
            "Outro Usuário",
            "caio@email.com");

        // Configuramos o Repository para fingir que encontrou
        // esse usuário quando procurar pelo e-mail.
        userRepositoryMock
            .Setup(x => x.GetByEmail("caio@email.com"))
            .Returns(existingUser);

        // Criamos o Handler usando os mocks.
        var handler = new CreateUserHandler(
            userRepositoryMock.Object,
            validatorMock.Object);

        // Tentamos criar outro usuário usando
        // um e-mail que já existe.
        var request = new CreateUserRequest
        {
            Nome = "Caio",
            Email = "caio@email.com"
        };


        // ========================================================
        // ACT + ASSERT
        // ========================================================
        // Esperamos que o Handler lance uma ArgumentException.

        var exception = Assert.Throws<ArgumentException>(
            () => handler.Handle(request));


        // Verifica se a mensagem da exceção está correta.
        Assert.Equal(
            "Este email já está cadastrado.",
            exception.Message);
    }
}
