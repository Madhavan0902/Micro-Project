using CelebrationPortal.API.DTOs;

using CelebrationPortal.API.Services;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

namespace CelebrationPortal.API.Controllers

{

    [ApiController]

    [Route("api/wish")]

    public class WishController : ControllerBase

    {

        private readonly IWishService _wishService;

        public WishController(IWishService wishService)

        {

            _wishService = wishService;

        }

        /// <summary>
        /// Post a new wish
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [Authorize(Roles = "Employee,HR,Admin")]

        [HttpPost("post")]

        public async Task<IActionResult> PostWish([FromBody] WishRequest req)

        {

            var wish = await _wishService.PostWishAsync(req);

            return Ok(wish);

        }
        /// <summary>
        /// Get all wishes for a specific employee
        /// </summary>
        /// <param name="empId"></param>
        /// <returns></returns>

        [Authorize(Roles = "Employee,HR,Admin")]

        [HttpGet("for/{empId}")]

        public async Task<IActionResult> GetWishes(string empId)

        {

            var wishes = await _wishService.GetWishesForUserAsync(empId);

            return Ok(wishes);

        }

        /// <summary>
        ///  Update an existing wish
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newMessage"></param>
        /// <returns></returns>
        [Authorize(Roles = "Employee,HR,Admin")]

        [HttpPut("update/{id}")]

        public async Task<IActionResult> UpdateWish(int id, [FromBody] string newMessage)

        {

            var updated = await _wishService.UpdateWishAsync(id, newMessage);

            return updated != null ? Ok(updated) : NotFound();

        }
        /// <summary>
        /// Delete a wish by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        [Authorize(Roles = "Employee,HR,Admin")]

        [HttpDelete("delete/{id}")]

        public async Task<IActionResult> DeleteWish(int id)

        {

            var result = await _wishService.DeleteWishAsync(id);

            return result ? Ok("Wish deleted") : NotFound();

        }

        /// <summary>
        /// Add a reply to a wish
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>

        [Authorize(Roles = "Employee,HR,Admin")]

        [HttpPost("reply")]

        public async Task<IActionResult> AddReply([FromBody] ReplyRequest req)

        {

            var reply = await _wishService.AddReplyAsync(req);

            return Ok(reply);

        }
        /// <summary>
        /// Update an existing reply
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newMessage"></param>
        /// <returns></returns>

        [Authorize(Roles = "Employee,HR,Admin")]

        [HttpPut("reply/update/{id}")]

        public async Task<IActionResult> UpdateReply(int id, [FromBody] string newMessage)

        {

            var reply = await _wishService.UpdateReplyAsync(id, newMessage);

            return reply != null ? Ok(reply) : NotFound();

        }

        /// <summary>
        /// Delete a reply by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "Employee,HR,Admin")]

        [HttpDelete("reply/delete/{id}")]

        public async Task<IActionResult> DeleteReply(int id)

        {

            var success = await _wishService.DeleteReplyAsync(id);

            return success ? Ok("Reply deleted") : NotFound();

        }

        /// <summary>
        /// Get all replies for a specific wish
        /// </summary>
        /// <param name="wishId"></param>
        /// <returns></returns>
        [Authorize(Roles = "Employee,HR,Admin")]

        [HttpGet("replies/{wishId}")]

        public async Task<IActionResult> GetReplies(int wishId)

        {

            var replies = await _wishService.GetRepliesForWishAsync(wishId);

            return Ok(replies);

        }

    }

}
 