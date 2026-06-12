using JiraLike.Application.Users.Commands;
using JiraLike.Application.Users.DTOs;
using JiraLike.Application.Users.Interfaces;
using JiraLike.Application.Common.Interfaces;
using JiraLike.Application.Common.Exceptions;
using JiraLike.Domain.Entities;
using MediatR;

namespace JiraLike.Application.Users.Handlers;

public class CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork) : IRequestHandler<CreateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if(await userRepository.GetByUsernameAsync(request.Username, cancellationToken) is not null)
            throw new ConflictException("Username already exists");

        if(await userRepository.GetByEmailAsync(request.Email, cancellationToken) is not null)
            throw new ConflictException("Email already exists");

        var (hashedPassword, passwordSalt) = passwordHasher.HashPassword(request.Password);
        var user = new User(request.Username, request.Email, hashedPassword, passwordSalt, request.Role);

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return UserDto.FromEntity(user);
    }
}