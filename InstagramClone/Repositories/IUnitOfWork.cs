namespace InstagramClone.Repositories;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Post> Posts { get; }
    IGenericRepository<Like> Likes { get; }
    IGenericRepository<Comment> Comments { get; }
    IGenericRepository<Follow> Follows { get; }
    IGenericRepository<PostMedia> PostMedia { get; }
    
    Task<int> CompleteAsync();
}
