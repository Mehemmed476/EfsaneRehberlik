using BookAPP.Data.Contexts;
using BookAPP.Data.Repository.Abstractions;
using BookAPP.Domain.Models.Common;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace BookAPP.Data.Repository.Implementations;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    private readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<T> CreateAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);

        return entity;
    }

    public bool Delete(T entity)
    {
        _context.Set<T>().Remove(entity);
        return true;
    }

    public Task<List<T>> GetAllAsync()
    {
        var entities = _context.Set<T>().ToListAsync();

        return entities;
    }

    public async Task<T> GetByIdAsync(Guid id)
    {
        var entity = await _context.Set<T>().FirstOrDefaultAsync(t => t.Id == id);

        return entity;
    }

    public async Task<int> SaveChangeAsync()
    {
        int result = await _context.SaveChangesAsync();

        return result;
    }

    public T Update(T entity)
    {
        _context.Set<T>().Update(entity);

        return entity;
    }
}
