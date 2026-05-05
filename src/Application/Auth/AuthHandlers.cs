using Application.Common.Interfaces;
using Application.Common.Models;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Auth;
public record RegisterCommand(string FullName, string Email, string Password) : IRequest<AuthResponseDto>;
public class RegisterValidator : AbstractValidator<RegisterCommand> { public RegisterValidator(){ RuleFor(x=>x.FullName).NotEmpty(); RuleFor(x=>x.Email).EmailAddress(); RuleFor(x=>x.Password).MinimumLength(6);} }
public class RegisterHandler(IUnitOfWork uow, IPasswordHasher hasher, IJwtTokenService jwt) : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(RegisterCommand r, CancellationToken ct)
    {
        var users = uow.Repository<User>();
        if (await users.Query().AnyAsync(x => x.Email == r.Email, ct)) throw new InvalidOperationException("Email already exists");
        var customerRole = await uow.Repository<Role>().Query().FirstAsync(x => x.Name == AppRoles.Customer, ct);
        var user = new User { FullName = r.FullName, Email = r.Email, PasswordHash = hasher.Hash(r.Password) };
        await users.AddAsync(user, ct);
        await uow.Repository<UserRole>().AddAsync(new UserRole { User = user, Role = customerRole }, ct);
        await uow.SaveChangesAsync(ct);
        return new AuthResponseDto(jwt.GenerateAccessToken(user.Id, user.Email, new[] { AppRoles.Customer }), Guid.NewGuid().ToString("N"));
    }
}
public record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;
public class LoginHandler(IUnitOfWork uow, IPasswordHasher hasher, IJwtTokenService jwt) : IRequestHandler<LoginCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(LoginCommand r, CancellationToken ct)
    {
        var user = await uow.Repository<User>().Query().Include(x=>x.UserRoles).ThenInclude(x=>x.Role).FirstOrDefaultAsync(x => x.Email == r.Email, ct) ?? throw new UnauthorizedAccessException();
        if (!hasher.Verify(r.Password, user.PasswordHash)) throw new UnauthorizedAccessException();
        var roles = user.UserRoles.Select(x => x.Role.Name).ToArray();
        return new AuthResponseDto(jwt.GenerateAccessToken(user.Id, user.Email, roles), Guid.NewGuid().ToString("N"));
    }
}
public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponseDto>;
public class RefreshHandler : IRequestHandler<RefreshTokenCommand, AuthResponseDto> { public Task<AuthResponseDto> Handle(RefreshTokenCommand r, CancellationToken ct)=>Task.FromResult(new AuthResponseDto(string.Empty,r.RefreshToken)); }
