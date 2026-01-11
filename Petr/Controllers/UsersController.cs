using Microsoft.AspNetCore.Mvc;
using Petr.Data;
using Petr.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Identity;
using Petr.Interface;
using System.Data;

namespace Petr.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IResponseHelper _responseHelper;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IStringLocalizer<UsersController> _localizer;

        public UsersController(IUserRepository userRepo, IPasswordHasher<User> passwordHasher,
            IResponseHelper responseHelper,
            IStringLocalizer<UsersController> localizer)
        {
            _userRepo = userRepo;
            _passwordHasher = passwordHasher;
            _responseHelper = responseHelper;
            _localizer = localizer;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var role = await _userRepo.GetAllAsync();
            return Ok(await _responseHelper.AppResponse_Petr(
            role,
       role != null ? "Records Fetch Successfully" : "UserNotFound",
            false, role != null, role != null ? ResponseCode.Success : ResponseCode.UserNotFound
            ));
            //return Ok(users);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return NotFound(new { message = _localizer["UserNotFound"] });
            return Ok(await _responseHelper.AppResponse_Petr(
         user,
         user != null ? "Successfull" : "UserNotFound",
         false, user != null, user != null ? ResponseCode.Success : ResponseCode.UserNotFound
     ));
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
        {
            var existing = await _userRepo.GetByUsernameAsync(req.Username);
            if (existing != null) return Conflict(new { message = _localizer["UserExists"] });

            var user = new User { Id = Guid.NewGuid(), Username = req.Username, Email = req.Email, CreatedAt = DateTime.UtcNow };
            user.PasswordHash = _passwordHasher.HashPassword(user, req.Password);
            await _userRepo.CreateAsync(user);
            var result= CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
            return Ok(await _responseHelper.AppResponse_Petr(result,
              result != null ? "User Created Successfully" : "Something Wents wrong",
              false, result != null, result != null ? ResponseCode.Success : ResponseCode.ValidationError
            ));
        }

        [HttpPost("UpdateUser")]
        [Authorize]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest req)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return NotFound(new { message = _localizer["UserNotFound"] });
            user.Username = req.Username;user.Email = req.Email;
            if (!string.IsNullOrEmpty(req.Password))
                user.PasswordHash = _passwordHasher.HashPassword(user, req.Password);
            await _userRepo.UpdateAsync(user);
            return Ok(await _responseHelper.AppResponse_Petr("",
          "" != null ? "Records Updated Successfully" : "Something Wents wrong",
          false, "" != null, "" != null ? ResponseCode.Success : ResponseCode.ValidationError
        ));
            
        }

        [HttpPost("UpdateStatuss")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return NotFound(new { message = _localizer["UserNotFound"] });
            await _userRepo.DeleteAsync(id);
            return Ok(await _responseHelper.AppResponse_Petr("",
         "" != null ? "Records Updated Successfully" : "Something Wents wrong",
         false, "" != null, "" != null ? ResponseCode.Success : ResponseCode.ValidationError
       ));
        }

        [HttpPost("UpdateRole")]
        [Authorize]
        public async Task<IActionResult> AssignRole(Guid id, Guid roleId)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return NotFound(new { message = _localizer["UserNotFound"] });
            await _userRepo.AssignRoleAsync(id, roleId);
            return Ok(await _responseHelper.AppResponse_Petr("", "" != null ? 
                "Role Updated Successfully" : "Something Wents wrong", false, "" != null, 
                "" != null ? ResponseCode.Success : ResponseCode.ValidationError));
        }
    }

    
}