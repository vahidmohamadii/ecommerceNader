using Application.Categories; using Domain.Entities; using MediatR; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;
[ApiController, Route("api/categories")]
public class CategoriesController(ISender sender):ControllerBase
{ [HttpGet,AllowAnonymous] public Task<IReadOnlyCollection<Category>> Get()=>sender.Send(new GetCategoriesQuery());
[HttpPost,Authorize(Roles=AppRoles.Admin)] public async Task<IActionResult> Post(CreateCategoryCommand c)=>Ok(await sender.Send(c));
[HttpPut("{id:guid}"),Authorize(Roles=AppRoles.Admin)] public async Task<IActionResult> Put(Guid id,UpdateCategoryCommand c){await sender.Send(c with {Id=id}); return NoContent();}
[HttpDelete("{id:guid}"),Authorize(Roles=AppRoles.Admin)] public async Task<IActionResult> Delete(Guid id){await sender.Send(new DeleteCategoryCommand(id)); return NoContent();} }
