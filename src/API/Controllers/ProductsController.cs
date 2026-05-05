using Application.Products;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace API.Controllers;
[ApiController, Route("api/products")]
public class ProductsController(ISender sender, Application.Common.Interfaces.IUnitOfWork uow) : ControllerBase
{
    [HttpGet] [AllowAnonymous]
    public Task<Application.Common.Models.PagedResult<Application.Common.Models.ProductDto>> Get([FromQuery] GetProductsQuery query) => sender.Send(query);
    [HttpGet("{id:guid}")] [AllowAnonymous]
    public Task<Application.Common.Models.ProductDto?> GetById(Guid id) => sender.Send(new GetProductByIdQuery(id));
    [HttpPost] [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Seller}")] public async Task<IActionResult> Post(CreateProductCommand command)=>Ok(await sender.Send(command));
    [HttpPut("{id:guid}")] [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Seller}")] public async Task<IActionResult> Put(Guid id, UpdateProductCommand command){await sender.Send(command with { Id = id }); return NoContent();}
    [HttpDelete("{id:guid}")] [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Seller}")] public async Task<IActionResult> Delete(Guid id){await sender.Send(new DeleteProductCommand(id)); return NoContent();}
    [HttpGet("{id:guid}/qrcode")] [AllowAnonymous] public async Task<IActionResult> GetQr(Guid id){var q=await uow.Repository<ProductQrCode>().Query().FirstOrDefaultAsync(x=>x.ProductId==id); return q is null?NotFound():File(q.QrCodePng,"image/png");}
    [HttpGet("{id:guid}/qrcode/download")] [AllowAnonymous] public async Task<IActionResult> DownloadQr(Guid id){var q=await uow.Repository<ProductQrCode>().Query().FirstOrDefaultAsync(x=>x.ProductId==id); return q is null?NotFound():File(q.QrCodePng,"image/png",$"product-{id}-qrcode.png");}
}
