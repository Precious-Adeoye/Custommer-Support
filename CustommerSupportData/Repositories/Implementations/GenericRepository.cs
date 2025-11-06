using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustommerSupportData.Context;
using CustommerSupportData.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CustommerSupportData.Repositories.Implementations
{
    internal class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public virtual async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public virtual async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
        public virtual async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        public virtual void Remove(T entity) => _dbSet.Remove(entity);
        public virtual void Update(T entity) => _dbSet.Update(entity);
    }
}
