using Application.Admin; using Domain.Entities; using MediatR; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;
[ApiController, Route("api/admin"), Authorize(Roles=AppRoles.Admin)]
public class AdminController(ISender sender):ControllerBase
{ [HttpGet("users")] public Task<IReadOnlyCollection<Application.Common.Models.UserDto>> GetUsers()=>sender.Send(new GetUsersQuery());
[HttpPut("users/{id:guid}/roles")] public async Task<IActionResult> UpdateRoles(Guid id,[FromBody] string[] roles){await sender.Send(new UpdateUserRolesCommand(id,roles)); return NoContent();} }
