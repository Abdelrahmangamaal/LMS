using LMS.BLL.Helper;
using LMS.DAL.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Repository
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class, new()
    {
        ApplicationContext _db;
        IQueryable<TEntity> _dbSet;
        public GenericRepository(ApplicationContext db)
        {
            _db = db;
            _dbSet = _db.Set<TEntity>();
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        List<Expression<Func<TEntity, object>>>? includeProperties = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            if (includeProperties != null)
                foreach (var includeProperty in includeProperties)
                    query = query.Include(includeProperty);

            return await query.ToListAsync();
        }

        public async Task<TEntity> GetByAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        List<Expression<Func<TEntity, object>>>? includeProperties = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includeProperties != null)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }

            return await query.FirstOrDefaultAsync();
        }
        public bool create(TEntity obj)
        {
          try
            {
                _db.Add(obj);
                return true;
            }
            catch(Exception ex) 
            { 
                // log
                ExceptionLogger.Logs(ex.InnerException.Message);
                return false;
            }
        }
        public bool update(TEntity obj)
        {
            try
            {
                _db.Update(obj);
                return true;
            }
            catch (Exception ex)
            {
                // log
                ExceptionLogger.Logs(ex.InnerException.Message);
                return false;
            }
        }
        public bool delete(TEntity obj)
        {
            try
            {
                _db.Update(obj);
                return true;
            }
            catch (Exception ex)
            {
                // log
                ExceptionLogger.Logs(ex.InnerException.Message);
                return false;
            }
        }
        public async Task<bool> saveAsync()
        {
            try
            {
                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                // log
                ExceptionLogger.Logs(ex.InnerException.Message);
                return false;
            }
          
        }

    }
    public interface IGenericRepository<TEntity>where TEntity : class,new()
    {
        public Task<IEnumerable<TEntity>> GetAllAsync(
       Expression<Func<TEntity, bool>>? filter = null,
       List<Expression<Func<TEntity, object>>>? includeProperties = null);

        public Task<TEntity> GetByAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        List<Expression<Func<TEntity, object>>>? includeProperties = null);
        public bool create(TEntity obj);
        public bool update(TEntity obj);
        public bool delete(TEntity obj);
        public Task<bool> saveAsync();
    }
}
