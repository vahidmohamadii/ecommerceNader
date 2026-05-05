using Application.Carts; using Domain.Entities; using MediatR; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;
[ApiController, Route("api/cart"), Authorize(Roles=AppRoles.Customer)]
public class CartController(ISender sender):ControllerBase
{ [HttpGet] public Task<Cart?> Get()=>sender.Send(new GetCartQuery());
[HttpPost("items")] public async Task<IActionResult> Add(AddCartItemCommand c){await sender.Send(c); return NoContent();}
[HttpPut("items/{id:guid}")] public async Task<IActionResult> Update(Guid id,UpdateCartItemCommand c){await sender.Send(c with {Id=id}); return NoContent();}
[HttpDelete("items/{id:guid}")] public async Task<IActionResult> Delete(Guid id){await sender.Send(new DeleteCartItemCommand(id)); return NoContent();} }
