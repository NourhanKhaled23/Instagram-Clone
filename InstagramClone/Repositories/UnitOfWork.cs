using InstagramClone.Data;
using InstagramClone.Models;

namespace InstagramClone.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Posts = new GenericRepository<Post>(_context);
        Likes = new GenericRepository<Like>(_context);
        Comments = new GenericRepository<Comment>(_context);
        Follows = new GenericRepository<Follow>(_context);
        FollowRequests = new GenericRepository<FollowRequest>(_context);
        Notifications = new GenericRepository<Notification>(_context);
        Blocks = new GenericRepository<Block>(_context);
        ProfileVisits = new GenericRepository<ProfileVisit>(_context);
        PostReports = new GenericRepository<PostReport>(_context);
        Stories = new GenericRepository<Story>(_context);
        StoryViews = new GenericRepository<StoryView>(_context);
        StoryReactions = new GenericRepository<StoryReaction>(_context);
    }

    public IGenericRepository<Post> Posts { get; private set; }
    public IGenericRepository<Like> Likes { get; private set; }
    public IGenericRepository<Comment> Comments { get; private set; }
    public IGenericRepository<Follow> Follows { get; private set; }
    public IGenericRepository<FollowRequest> FollowRequests { get; private set; }
    public IGenericRepository<Notification> Notifications { get; private set; }
    public IGenericRepository<Block> Blocks { get; private set; }
    public IGenericRepository<ProfileVisit> ProfileVisits { get; private set; }
    public IGenericRepository<PostReport> PostReports { get; private set; }
    public IGenericRepository<Story> Stories { get; private set; }
    public IGenericRepository<StoryView> StoryViews { get; private set; }
    public IGenericRepository<StoryReaction> StoryReactions { get; private set; }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
