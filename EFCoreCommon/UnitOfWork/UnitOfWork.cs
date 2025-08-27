using EFCoreCommon.Context;
using EFCoreCommon.Repositories.Implementations;
using EFCoreCommon.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace EFCoreCommon.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaction;
        
        private IGameClubRepository? _gameClubs;
        private IClubEventRepository? _clubEvents;
        private IUserRepository? _users;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IGameClubRepository GameClubs => 
            _gameClubs ??= new GameClubRepository(_context);

        public IClubEventRepository ClubEvents => 
            _clubEvents ??= new ClubEventRepository(_context);

        public IUserRepository Users => 
            _users ??= new UserRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            // Update timestamps for entities
            var entries = _context.ChangeTracker.Entries()
                .Where(e => e.Entity is Model.BaseEntity && 
                           (e.State == Microsoft.EntityFrameworkCore.EntityState.Added || 
                            e.State == Microsoft.EntityFrameworkCore.EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (Model.BaseEntity)entry.Entity;
                
                if (entry.State == Microsoft.EntityFrameworkCore.EntityState.Added)
                {
                    entity.CreatedTime = DateTime.UtcNow;
                    entity.UpdatedTime = DateTime.UtcNow;
                }
                else if (entry.State == Microsoft.EntityFrameworkCore.EntityState.Modified)
                {
                    entity.UpdatedTime = DateTime.UtcNow;
                    // Prevent updating CreatedTime
                    entry.Property("CreatedTime").IsModified = false;
                }
            }

            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}