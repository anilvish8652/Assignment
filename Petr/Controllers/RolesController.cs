using Microsoft.AspNetCore.Mvc;
using Petr.Data;
using Petr.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Petr.Interface;
using System.Data;

namespace Petr.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleRepository _roleRepo;
        private readonly IStringLocalizer<RolesController> _localizer;
        private readonly IResponseHelper _responseHelper;

        public RolesController(IRoleRepository roleRepo,
                        IResponseHelper responseHelper,IStringLocalizer<RolesController> localizer)
        {
            _roleRepo = roleRepo;
            _localizer = localizer;
            _responseHelper = responseHelper;

        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var role = await _roleRepo.GetAllAsync();
            return Ok(await _responseHelper.AppResponse_Petr(
            role,
        role.Count > 0 ? "Successfull" : "No Records Found",
            false, role.Count > 0, role.Count > 0 ? ResponseCode.Success : ResponseCode.UserNotFound
            ));
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(Guid id)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null) return NotFound(new { message = _localizer["RoleNotFound"] });
            return Ok(await _responseHelper.AppResponse_Petr(
        role,
        role != null ? "Successfull" : "UserNotFound",
        false, role != null, role != null ? ResponseCode.Success : ResponseCode.UserNotFound
    ));
        }

        [HttpPost("{CreateRole}")]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateRoleRequest req)
        {
            var existing = await _roleRepo.GetByNameAsync(req.Name);
            if (existing != null) return Conflict(new { message = _localizer["RoleExists"] });
            var role = new Role { Id = Guid.NewGuid(), Name = req.Name, Description = req.Description };
            await _roleRepo.CreateAsync(role);
            var result= CreatedAtAction(nameof(_roleRepo.GetByIdAsync), new { id = role.Id }, role);
            return Ok(await _responseHelper.AppResponse_Petr(result,
             result != null ? "User Created Successfully" : "Something Wents wrong",
             false, result != null, result != null ? ResponseCode.Success : ResponseCode.ValidationError
           ));
        }

        [HttpPost("UpdateRecords")]
        [Authorize]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleRequest req)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null) return NotFound(new { message = _localizer["RoleNotFound"] });
            role.Name = req.Name;
            role.Description = req.Description;
            await _roleRepo.UpdateAsync(role);
            return Ok(await _responseHelper.AppResponse_Petr("",
                     "" != null ? "Records Updated Successfully" : "Something Wents wrong",
                     false, "" != null, "" != null ? ResponseCode.Success : ResponseCode.ValidationError
                   ));
        }

        [HttpPost("UpdateStatus")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null) return NotFound(new { message = _localizer["RoleNotFound"] });
            await _roleRepo.DeleteAsync(id);
            return Ok(await _responseHelper.AppResponse_Petr("",
         "" != null ? "Records Updated Successfully" : "Something Wents wrong",
         false, "" != null, "" != null ? ResponseCode.Success : ResponseCode.ValidationError
       ));
        }
    }


}