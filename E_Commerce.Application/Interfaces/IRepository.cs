using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Interfaces

{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> specification ,CancellationToken ct = default);
        Task<T?> GetByIdWithSpecAsync(ISpecification<T> specification, CancellationToken ct = default);
        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
        Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);

        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);

    }
}
