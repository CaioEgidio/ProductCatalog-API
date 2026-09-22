using ProductCatalog.Application.DTOs;
using ProductCatalog.Application.UseCases.CreateUser;
using ProductCatalog.Application.UseCases.GetAllUsers;
using ProductCatalog.Application.UseCases.GetUserById;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Services;

public class UserService
{
    private readonly CreateUserHandler _createUserHandler;
    private readonly GetAllUsersHandler _getAllUsersHandler;
    private readonly GetUserByIdHandler _getUserByIdHandler;

    public UserService(
        CreateUserHandler createUserHandler,
        GetAllUsersHandler getAllUsersHandler,
        GetUserByIdHandler getUserByIdHandler)
    {
        _createUserHandler = createUserHandler;
        _getAllUsersHandler = getAllUsersHandler;
        _getUserByIdHandler = getUserByIdHandler;
    }

    public User Create(CreateUserRequest request)
    {
        return _createUserHandler.Handle(request);
    }

    public List<User> GetAll()
    {
        return _getAllUsersHandler.Handle();
    }

    public User? GetById(Guid id)
    {
        return _getUserByIdHandler.Handle(id);
    }
}
