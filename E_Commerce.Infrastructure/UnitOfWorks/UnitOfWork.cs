using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.UnitOfWorks
{
    public class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<Type,object> _repositories =[];
        public IRepository<T> GetRepository<T>() where T : BaseEntity
        {
            var type = typeof(T);
            if (_repositories.TryGetValue(type, out var repo))
                return (IRepository<T>)repo;

            var newRepo = new Repository<T>(dbContext);
            _repositories[type] = newRepo;
            return newRepo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
          => await dbContext.SaveChangesAsync(ct);

        
    }
}
