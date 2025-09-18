using CelebrationPortal.API.DTOs;
using CelebrationPortal.API.Models;

public interface IWishService
{
    // === Wishes ===
    Task<Wish> PostWishAsync(WishRequest req);
    Task<List<object>> GetWishesForUserAsync(string empId);

    Task<Wish?> UpdateWishAsync(int id, string newMessage);
    Task<bool> DeleteWishAsync(int id);

    // === Replies ===
    Task<Reply> AddReplyAsync(ReplyRequest req);
    Task<Reply?> UpdateReplyAsync(int id, string newMessage);
    Task<bool> DeleteReplyAsync(int id);
    Task<List<Reply>> GetRepliesForWishAsync(int wishId);

    // === Daily Scheduler (Hangfire) ===
    Task SendDailyCelebrationMailsAsync();
}
