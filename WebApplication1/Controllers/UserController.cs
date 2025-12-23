using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.DALs;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[action]")] // 這會讓你的網址變成 /GetMessages 而不是 /UserControllers/GetMessages
    public class UserController : Controller
    {
        [HttpPost("Register")]
        public IActionResult Register([FromBody] User request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            UserDALs obj = new UserDALs();
            Boolean isAuthorized = obj.Authorize(request.Name, request.Password);

            if (isAuthorized)
            {
                return Ok(new { Message = "User is authorized", Success = true });
            }
            else
            {
                return Ok(new { Message = "User is not authorized", Success = false });
            }
        }

        [HttpGet("GetMessages")]
        public IActionResult GetMessages()
        {
            UserDALs dal = new UserDALs();
            var list = dal.GetAllMessages();
            return Ok(list);
        }

        [HttpPost("PostMessage")]
        public IActionResult PostMessage([FromBody] Message request)
        {
            if (request == null || string.IsNullOrEmpty(request.MainContent))
            {
                return BadRequest(new { Message = "內容不能為空" });
            }

            UserDALs dal = new UserDALs();
            bool success = dal.AddMessage(request);

            if (success)
            {
                return Ok(new { Message = "留言成功" });
            }
            else
            {
                return BadRequest(new { Message = "資料庫寫入失敗" });
            }
        }
    }
}