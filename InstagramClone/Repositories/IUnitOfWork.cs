namespace InstagramClone.Repositories;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Post> Posts { get; }
    IGenericRepository<Like> Likes { get; }
    IGenericRepository<Comment> Comments { get; }
    IGenericRepository<Follow> Follows { get; }
    IGenericRepository<FollowRequest> FollowRequests { get; }
    IGenericRepository<Notification> Notifications { get; }
    IGenericRepository<Block> Blocks { get; }
    IGenericRepository<ProfileVisit> ProfileVisits { get; }
    IGenericRepository<PostReport> PostReports { get; }
    
    Task<int> CompleteAsync();
}
