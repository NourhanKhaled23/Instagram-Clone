namespace InstagramClone.Interfaces;

public interface IBlockService
{
    Task<bool> BlockUserAsync(string blockerId, string blockedId);
    Task<bool> UnblockUserAsync(string blockerId, string unblockedId);
    Task<bool> IsBlockedAsync(string userA, string userB);
    Task<IEnumerable<ApplicationUser>> GetBlockedUsersAsync(string userId);
}
