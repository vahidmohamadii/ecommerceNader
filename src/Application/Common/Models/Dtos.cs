namespace Application.Common.Models;
public record PagedResult<T>(IReadOnlyCollection<T> Items, int PageNumber, int PageSize, int TotalCount);
public record ProductDto(Guid Id, string Name, string Description, decimal Price, string ExternalInfoUrl, Guid CategoryId, Guid BrandId, Guid SellerId);
public record AuthResponseDto(string AccessToken, string RefreshToken);
public record UserDto(Guid Id, string FullName, string Email, string[] Roles);
