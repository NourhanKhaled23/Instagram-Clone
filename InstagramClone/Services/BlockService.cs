namespace InstagramClone.Services;

public class BlockService(IUnitOfWork unitOfWork) : IBlockService
{
    public async Task<bool> BlockUserAsync(string blockerId, string blockedId)
    {
        if (blockerId == blockedId) return false;

        var existingBlock = await unitOfWork.Blocks.FirstOrDefaultAsync(b => b.BlockerId == blockerId && b.BlockedId == blockedId);
        if (existingBlock != null) return true;

        // 1. Remove mutual follows
        var follows = await unitOfWork.Follows.FindAsync(f => 
            (f.FollowerId == blockerId && f.FollowingId == blockedId) || 
            (f.FollowerId == blockedId && f.FollowingId == blockerId)
        );

        foreach (var follow in follows)
        {
            unitOfWork.Follows.Remove(follow);
        }

        // 2. Add block
        var block = new Block
        {
            BlockerId = blockerId,
            BlockedId = blockedId,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.Blocks.AddAsync(block);
        return await unitOfWork.CompleteAsync() > 0;
    }

    public async Task<bool> UnblockUserAsync(string blockerId, string unblockedId)
    {
        var block = await unitOfWork.Blocks.FirstOrDefaultAsync(b => b.BlockerId == blockerId && b.BlockedId == unblockedId);
        if (block == null) return false;

        unitOfWork.Blocks.Remove(block);
        return await unitOfWork.CompleteAsync() > 0;
    }

    public async Task<bool> IsBlockedAsync(string userA, string userB)
    {
        // Bidirectional check: Is userA blocked by userB OR userB blocked by userA?
        var block = await unitOfWork.Blocks.FirstOrDefaultAsync(b => 
            (b.BlockerId == userA && b.BlockedId == userB) || 
            (b.BlockerId == userB && b.BlockedId == userA)
        );
        return block != null;
    }

    public async Task<IEnumerable<ApplicationUser>> GetBlockedUsersAsync(string userId)
    {
        var blocks = await unitOfWork.Blocks.FindAsync(b => b.BlockerId == userId, new[] { "Blocked" });
        return blocks.Select(b => b.Blocked);
    }
}
