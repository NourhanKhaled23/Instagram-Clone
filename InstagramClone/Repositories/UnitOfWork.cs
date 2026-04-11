using InstagramClone.Data;

namespace InstagramClone.Repositories;

public class UnitOfWork : IUnitOfWork
{
    public UnitOfWork(ApplicationDbContext context) { }

    public IGenericRepository<Post> Posts => null!;
    public IGenericRepository<Like> Likes => null!;
    public IGenericRepository<Comment> Comments => null!;
    public IGenericRepository<Follow> Follows => null!;
    public IGenericRepository<PostMedia> PostMedia => null!;

    public Task<int> CompleteAsync() => Task.FromResult(0);
    public void Dispose() { }
}
