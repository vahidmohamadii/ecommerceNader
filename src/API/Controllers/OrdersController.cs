using Application.Orders; using Domain.Entities; using MediatR; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;
[ApiController, Route("api/orders"), Authorize(Roles=AppRoles.Customer)]
public class OrdersController(ISender sender):ControllerBase
{ [HttpGet] public Task<IReadOnlyCollection<Order>> Get()=>sender.Send(new GetOrdersQuery());
[HttpGet("{id:guid}")] public Task<Order?> GetById(Guid id)=>sender.Send(new GetOrderByIdQuery(id));
[HttpPost] public async Task<IActionResult> Post(){ return Ok(await sender.Send(new CreateOrderCommand())); } }
