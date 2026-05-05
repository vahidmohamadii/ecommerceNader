using Domain.Common;
namespace Application.Common.Interfaces;
public interface IRepository<T> where T : BaseEntity
{
    IQueryable<T> Query();
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity);
}
public interface IUnitOfWork
{
    IRepository<T> Repository<T>() where T : BaseEntity;
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
public interface IJwtTokenService { string GenerateAccessToken(Guid userId, string email, IEnumerable<string> roles); }
public interface IPasswordHasher { string Hash(string input); bool Verify(string input, string hash); }
public interface IQrCodeService { byte[] GeneratePng(string content); }
public interface ICurrentUserService { Guid? UserId { get; } bool IsInRole(string role); }
