using CelebrationPortal.API.DTOs;
using CelebrationPortal.API.Data;
using CelebrationPortal.API.Models;
using CelebrationPortal.API.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CelebrationPortal.API.Services
{
    public class WishServiceImpl : IWishService
    {
        private readonly CelebrationDbContext _db;
        private readonly MailService _mail;
        private readonly ActivityLogger _logger;

        public WishServiceImpl(CelebrationDbContext db, MailService mail, ActivityLogger logger)
        {
            _db = db;
            _mail = mail;
            _logger = logger;
        }

        // === POST WISH ===
        public async Task<Wish> PostWishAsync(WishRequest req)
        {
            var wish = new Wish
            {
                RecipientEmpId = req.RecipientEmpId.Trim().ToUpper(),
                Occasion = req.Occasion,
                Message = req.Message,
                SenderUsername = req.SenderUsername,
                CreatedAt = DateTime.Now
            };

            _db.Wishes.Add(wish);
            await _db.SaveChangesAsync();

            // 🎉 Send Mail to celebrant
            var celebrant = await _db.EmployeeDetails
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(e => e.EmpId == req.RecipientEmpId);

            if (celebrant?.Employee != null)
            {
                string subject = $"🎉 New Wish for your {req.Occasion}!";
                string body = $"Hi {celebrant.Name},<br><br>{req.SenderUsername} wished you:<br><b>{req.Message}</b>";
                await _mail.SendMailAsync(celebrant.Employee.Email, subject, body);
            }

            // Log Activity
            _logger.Log(req.SenderUsername, req.SenderUsername, "Employee/HR/Admin",
                        "Posted Wish", req.RecipientEmpId, celebrant?.Name, req.Message);

            return wish;
        }

        // === GET WISHES FOR A USER ===
        public async Task<List<object>> GetWishesForUserAsync(string empId)
        {
            var wishes = await _db.Wishes
                .Include(w => w.Replies)
                .Where(w => w.RecipientEmpId.ToUpper() == empId.ToUpper())
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();

            // enrich with celebrant name
            return wishes.Select(w => new
            {
                w.Id,
                w.SenderUsername,
                w.RecipientEmpId,
                RecipientName = _db.EmployeeDetails.FirstOrDefault(e => e.EmpId == w.RecipientEmpId)?.Name,
                w.Occasion,
                w.Message,
                w.CreatedAt,
                Replies = w.Replies.Select(r => new
                {
                    r.Id,
                    r.ReplierUsername,
                    r.Message,
                    r.CreatedAt
                }).ToList()
            }).ToList<object>();
        }

        // === UPDATE WISH ===
        public async Task<Wish?> UpdateWishAsync(int id, string newMessage)
        {
            var wish = await _db.Wishes.FindAsync(id);
            if (wish == null) return null;

            wish.Message = newMessage;
            await _db.SaveChangesAsync();

            _logger.Log(wish.SenderUsername, wish.SenderUsername, "Employee/HR/Admin",
                        "Updated Wish", wish.RecipientEmpId, null, newMessage);

            return wish;
        }

        // === DELETE WISH ===
        public async Task<bool> DeleteWishAsync(int id)
        {
            var wish = await _db.Wishes.Include(w => w.Replies)
                .FirstOrDefaultAsync(w => w.Id == id);
            if (wish == null) return false;

            _db.Replies.RemoveRange(wish.Replies);
            _db.Wishes.Remove(wish);
            await _db.SaveChangesAsync();

            _logger.Log(wish.SenderUsername, wish.SenderUsername, "Employee/HR/Admin",
                        "Deleted Wish", wish.RecipientEmpId, null, wish.Message);

            return true;
        }

        // === ADD REPLY ===
        public async Task<Reply> AddReplyAsync(ReplyRequest req)
        {
            var reply = new Reply
            {
                WishId = req.WishId,
                ReplierUsername = req.ReplierUsername,
                Message = req.Message,
                CreatedAt = DateTime.Now
            };

            _db.Replies.Add(reply);
            await _db.SaveChangesAsync();

            // 🎉 Notify celebrant
            var wish = await _db.Wishes.FirstOrDefaultAsync(w => w.Id == req.WishId);
            if (wish != null)
            {
                var celebrant = await _db.EmployeeDetails.Include(e => e.Employee)
                    .FirstOrDefaultAsync(e => e.EmpId == wish.RecipientEmpId);

                if (celebrant?.Employee != null)
                {
                    string subject = $"💬 New Reply to your Wish!";
                    string body = $"Hi {celebrant.Name},<br><br>{req.ReplierUsername} replied:<br><b>{req.Message}</b>";
                    await _mail.SendMailAsync(celebrant.Employee.Email, subject, body);
                }
            }

            _logger.Log(req.ReplierUsername, req.ReplierUsername, "Employee/HR/Admin",
                        "Replied to Wish", null, null, req.Message);

            return reply;
        }

        // === UPDATE REPLY ===
        public async Task<Reply?> UpdateReplyAsync(int id, string newMessage)
        {
            var reply = await _db.Replies.FindAsync(id);
            if (reply == null) return null;

            reply.Message = newMessage;
            await _db.SaveChangesAsync();

            _logger.Log(reply.ReplierUsername, reply.ReplierUsername, "Employee/HR/Admin",
                        "Updated Reply", null, null, newMessage);

            return reply;
        }

        // === DELETE REPLY ===
        public async Task<bool> DeleteReplyAsync(int id)
        {
            var reply = await _db.Replies.FindAsync(id);
            if (reply == null) return false;

            _db.Replies.Remove(reply);
            await _db.SaveChangesAsync();

            _logger.Log(reply.ReplierUsername, reply.ReplierUsername, "Employee/HR/Admin",
                        "Deleted Reply");

            return true;
        }

        // === GET REPLIES FOR A WISH ===
        public async Task<List<Reply>> GetRepliesForWishAsync(int wishId)
        {
            return await _db.Replies
                .Where(r => r.WishId == wishId)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();
        }

        // === DAILY AUTO MAIL (7 AM) ===
        public async Task SendDailyCelebrationMailsAsync()
        {
            var today = DateTime.Today;

            var birthdays = await _db.EmployeeDetails.Include(e => e.Employee)
                .Where(e => e.DateOfBirth.Month == today.Month && e.DateOfBirth.Day == today.Day)
                .ToListAsync();

            var anniversaries = await _db.EmployeeDetails.Include(e => e.Employee)
                .Where(e => e.DateOfJoining.Month == today.Month && e.DateOfJoining.Day == today.Day)
                .ToListAsync();

            foreach (var emp in birthdays)
            {
                if (emp.Employee != null)
                {
                    string subject = $"🎂 Happy Birthday {emp.Name}!";
                    string body = $"Hi {emp.Name},<br><br>🎉 Wishing you a very Happy Birthday!";
                    await _mail.SendMailAsync(emp.Employee.Email, subject, body);
                }
            }

            foreach (var emp in anniversaries)
            {
                if (emp.Employee != null)
                {
                    string subject = $"🎊 Happy Work Anniversary {emp.Name}!";
                    string body = $"Hi {emp.Name},<br><br>🎉 Congratulations on your Work Anniversary!";
                    await _mail.SendMailAsync(emp.Employee.Email, subject, body);
                }
            }
        }
    }
}
