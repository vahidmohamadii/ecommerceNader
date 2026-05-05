using Application.Auth;
using Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace API.Controllers;
[ApiController, Route("api/auth")]
public class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("register")] [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    public Task<AuthResponseDto> Register([FromBody] RegisterCommand command) => sender.Send(command);
    [HttpPost("login")] [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    public Task<AuthResponseDto> Login([FromBody] LoginCommand command) => sender.Send(command);
    [HttpPost("refresh-token")]
    public Task<AuthResponseDto> Refresh([FromBody] RefreshTokenCommand command) => sender.Send(command);
}
