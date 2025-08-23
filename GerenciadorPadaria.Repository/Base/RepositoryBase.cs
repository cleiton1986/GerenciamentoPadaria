using GerenciamentoPadaria.DataACess;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoPadaria.Repository
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        private readonly Contexto _dbContextOptions;
        public RepositoryBase(Contexto dbContextOptions) {
            _dbContextOptions = dbContextOptions;
        }

        public async Task Add(T entity)
        {
             _dbContextOptions.Set<T>().AddAsync(entity);
            await _dbContextOptions.SaveChangesAsync();
        }

        public async Task Delete(T entity)
        {
            _dbContextOptions.Set<T>().Remove(entity);
            await _dbContextOptions.SaveChangesAsync(); 
        }

        public async Task<IEnumerable<T>> GetAll()
        {
           return await _dbContextOptions.Set<T>().ToListAsync<T>();         
        }

        public async Task<T> GetById(int id)
        {
            return await _dbContextOptions.Set<T>().FindAsync(id);
        }

        public async Task Update(T entity)
        {
            _dbContextOptions.Entry(entity).State = EntityState.Modified;
            _dbContextOptions.Update(entity);
            await _dbContextOptions.SaveChangesAsync(); 
        }
    }
}
