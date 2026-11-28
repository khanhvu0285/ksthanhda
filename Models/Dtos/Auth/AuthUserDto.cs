namespace Hotel.Models.Dtos.Auth;

public sealed record AuthUserDto(
    string UserName,
    Guid SecurityStamp,
    IReadOnlyList<string> Roles);
