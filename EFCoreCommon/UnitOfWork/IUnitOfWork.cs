using EFCoreCommon.Repositories.Interfaces;

namespace EFCoreCommon.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IGameClubRepository GameClubs { get; }
        IClubEventRepository ClubEvents { get; }
        IUserRepository Users { get; }
        
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}