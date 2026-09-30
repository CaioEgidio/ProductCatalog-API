using Moq;

using ProductCatalog.Application.Interfaces;
using ProductCatalog.Application.UseCases.GetAllUsers;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.UserTests;

public class GetAllUsersHandlerTests
{
    // ============================================================
    // TESTE 1
    // Verifica se o Handler retorna todos os usuários
    // encontrados pelo Repository.
    // ============================================================
    [Fact]
    public void Should_Return_All_Users()
    {
        // ========================================================
        // ARRANGE
        // ========================================================

        // Criamos um Repository falso.
        var userRepositoryMock = new Mock<IUserRepository>();

        // Criamos alguns usuários fictícios.
        var users = new List<User>
        {
            new User(
                "Caio",
                "caio@email.com"),

            new User(
                "João",
                "joao@email.com")
        };

        // Configuramos o Repository para retornar
        // nossa lista de usuários.
        userRepositoryMock
            .Setup(x => x.GetAll())
            .Returns(users);

        // Criamos o Handler usando o Repository falso.
        var handler = new GetAllUsersHandler(
            userRepositoryMock.Object);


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

        // Verifica se retornou exatamente 2 usuários.
        Assert.Equal(2, result.Count);

        // Verifica o nome do primeiro usuário.
        Assert.Equal("Caio", result[0].Nome);

        // Verifica o e-mail do primeiro usuário.
        Assert.Equal(
            "caio@email.com",
            result[0].Email);

        // Verifica o nome do segundo usuário.
        Assert.Equal("João", result[1].Nome);

        // Verifica o e-mail do segundo usuário.
        Assert.Equal(
            "joao@email.com",
            result[1].Email);

        // Verifica se o Repository.GetAll()
        // foi chamado exatamente uma vez.
        userRepositoryMock.Verify(
            x => x.GetAll(),
            Times.Once);
    }
}