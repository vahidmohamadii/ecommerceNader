using Application.Common.Interfaces;
using Domain.Common;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
namespace Persistence.Repositories;
public class GenericRepository<T>(AppDbContext db) : IRepository<T> where T : BaseEntity
{
    public IQueryable<T> Query() => db.Set<T>().AsQueryable();
    public Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) => db.Set<T>().FirstOrDefaultAsync(x => x.Id == id, ct)!;
    public Task AddAsync(T entity, CancellationToken ct = default) => db.Set<T>().AddAsync(entity, ct).AsTask();
    public void Update(T entity) => db.Set<T>().Update(entity);
    public void Remove(T entity) => db.Set<T>().Remove(entity);
}
public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public IRepository<T> Repository<T>() where T : BaseEntity => new GenericRepository<T>(db);
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
