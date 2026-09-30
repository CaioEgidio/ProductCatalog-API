using Moq;

using ProductCatalog.Application.Interfaces;
using ProductCatalog.Application.UseCases.GetUserById;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.UserTests;

public class GetUserByIdHandlerTests
{
    // ============================================================
    // TESTE 1
    // Verifica se o Handler retorna um usuário
    // quando o usuário existe.
    // ============================================================
    [Fact]
    public void Should_Return_User_When_User_Exists()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Criamos um Repository falso.
        var userRepositoryMock = new Mock<IUserRepository>();

        // Criamos um usuário fictício.
        var user = new User(
            "Caio",
            "caio@email.com");

        // Configuramos o Repository para retornar
        // esse usuário quando receber o ID dele.
        userRepositoryMock
            .Setup(x => x.GetById(user.Id))
            .Returns(user);

        // Criamos o Handler usando o Repository falso.
        var handler = new GetUserByIdHandler(
            userRepositoryMock.Object);


        // ========================================================
        // ACT
        // ========================================================

        // Executamos o Handler passando o ID do usuário.
        var result = handler.Handle(user.Id);


        // ========================================================
        // ASSERT
        // ========================================================

        // Verifica se um usuário foi retornado.
        Assert.NotNull(result);

        // Verifica se o ID está correto.
        Assert.Equal(user.Id, result.Id);

        // Verifica se o nome está correto.
        Assert.Equal(user.Nome, result.Nome);

        // Verifica se o e-mail está correto.
        Assert.Equal(user.Email, result.Email);

        // Verifica se o Repository.GetById()
        // foi chamado exatamente uma vez.
        userRepositoryMock.Verify(
            x => x.GetById(user.Id),
            Times.Once);
    }


    // ============================================================
    // TESTE 2
    // Verifica se o Handler retorna null quando
    // o usuário não existe.
    // ============================================================
    [Fact]
    public void Should_Return_Null_When_User_Does_Not_Exist()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Criamos um Repository falso.
        var userRepositoryMock = new Mock<IUserRepository>();

        // Criamos um ID de usuário que não existe.
        var userId = Guid.NewGuid();

        // Configuramos o Repository para retornar null.
        // Isso representa um usuário inexistente.
        userRepositoryMock
            .Setup(x => x.GetById(userId))
            .Returns((User?)null);

        // Criamos o Handler usando o Repository falso.
        var handler = new GetUserByIdHandler(
            userRepositoryMock.Object);


        // ========================================================
        // ACT
        // ========================================================

        // Executamos o Handler.
        var result = handler.Handle(userId);


        // ========================================================
        // ASSERT
        // ========================================================

        // Verifica se o resultado realmente é null.
        Assert.Null(result);

        // Verifica se o Repository.GetById()
        // foi chamado exatamente uma vez.
        userRepositoryMock.Verify(
            x => x.GetById(userId),
            Times.Once);
    }
}