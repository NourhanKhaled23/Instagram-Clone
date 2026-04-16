namespace InstagramClone.Repositories;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Post> Posts { get; }
    IGenericRepository<Like> Likes { get; }
    IGenericRepository<Comment> Comments { get; }
    IGenericRepository<Follow> Follows { get; }
    IGenericRepository<Notification> Notifications { get; }
    IGenericRepository<ProfileVisit> ProfileVisits { get; }
    
    Task<int> CompleteAsync();
}
