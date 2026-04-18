using BookAPP.Domain.Models.Common;


namespace BookAPP.Data.Repository.Abstractions;

public interface IRepository<T> where T : BaseEntity
{
    Task<List<T>> GetAllAsync();
    Task<T> GetByIdAsync(Guid id);

    Task<T> CreateAsync(T entity);
    T Update(T entity);
    bool Delete(T entity);
    Task<int> SaveChangeAsync();
}
