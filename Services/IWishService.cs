using CelebrationPortal.API.DTOs;
using CelebrationPortal.API.Models;

public interface IWishService
{
    Task<Wish> PostWishAsync(WishRequest req);
    Task<List<object>> GetWishesForUserAsync(string empId);

    Task<Wish?> UpdateWishAsync(int id, string newMessage);
    Task<bool> DeleteWishAsync(int id);

    Task<Reply> AddReplyAsync(ReplyRequest req);
    Task<Reply?> UpdateReplyAsync(int id, string newMessage);
    Task<bool> DeleteReplyAsync(int id);
    Task<List<Reply>> GetRepliesForWishAsync(int wishId);

    Task SendDailyCelebrationMailsAsync();
}
