using Application.Repositories.Interface;
using Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class GenericRepository<T>: IGenericRepository<T> where T : class
    {
        private readonly SchoolProjectDbContext _schProDbContext;
        public GenericRepository(SchoolProjectDbContext schProDbContext)
        {
            _schProDbContext = schProDbContext;
        }
        public IQueryable<T> GetAll()
        {
            return _schProDbContext.Set<T>();
        }
        public async Task<T> GetById(int id)
        {
            return await _schProDbContext.Set<T>().FindAsync(id);
        }
        public async Task Insert(T entity)
        {
            await _schProDbContext.Set<T>().AddAsync(entity);
        }
        public async Task InsertRange(List<T> entity)
        {
            await _schProDbContext.Set<T>().AddRangeAsync(entity);
        }
        public void Update(T entity)
        {
            _schProDbContext.Set<T>().Update(entity);
        }
        public async Task Delete(T entity)
        {
            _schProDbContext.Set<T>().Remove(entity);
        }
        public async Task<int> SaveChanges()
        {
            return await _schProDbContext.SaveChangesAsync();
        }
        public async Task DeleteRange(List<T> entity)
        {
            _schProDbContext.Set<T>().RemoveRange(entity);
        }

    }
}
