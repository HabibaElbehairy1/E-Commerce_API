using E_Commerce.Application.Interfaces;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Repositories
{
    public class Repository<T>(StoreDbContext dbContext) : IRepository<T> where T : BaseEntity
    {
        private readonly DbSet<T> _dbSet = dbContext.Set<T>();
        public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> specification, CancellationToken ct = default)
        {
            var query = ApplySpecification(specification);

            return await query.ToListAsync(ct);
        }

        public async Task<T?> GetByIdWithSpecAsync(ISpecification<T> specification , CancellationToken ct = default)
        {
            var query = ApplySpecification(specification);

            return await query.FirstOrDefaultAsync(ct);
        }
        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbSet
            .AsNoTracking()
            .ToListAsync(ct);
        }
        public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _dbSet
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public void Add(T entity)
        {
           _dbSet.Add(entity);
        }

        
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            entity.MarkAsDeleted();
        }

        private IQueryable<T> ApplySpecification(ISpecification<T> specification)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            if (specification.Criteria is not null)
            {
                query = query.Where(specification.Criteria);
            }

            foreach (var include in specification.Includes)
            {
                query = query.Include(include);
            }

            if (specification.OrderBy is not null)
            {
                query = query.OrderBy(specification.OrderBy);
            }
            else if (specification.OrderByDescending is not null)
            {
                query = query.OrderByDescending(
                    specification.OrderByDescending
                );
            }

            if (specification.IsPagingEnabled)
            {
                query = query
                    .Skip(specification.Skip)
                    .Take(specification.Take);
            }

            return query;
        }
    }
}
