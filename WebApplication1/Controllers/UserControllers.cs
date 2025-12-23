using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserControllers : Controller

    {
        [HttpPost("Register")]
        public IActionResult Register([FromBody] User request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            WebApplication1.DALs.UserDALs obj = new WebApplication1.DALs.UserDALs();
            Boolean isAuthorized = obj.Authorize(request.Name, request.Password);
            if (isAuthorized)
            {
                return Ok(new
                {
                    Message = "User is authorized",
                    Data = request
                });
            }
            else
            {
                return Ok(new
                {
                    Message = "User is not authorized",
                    Data = request
                });
            }
        }


    }
}
