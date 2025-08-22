using Medhasya.Smriti.Domain.Entities;
using MediatR;
using MessagePack;

namespace Medhasya.Smriti.Application.Users.Commands;

[MessagePackObject(keyAsPropertyName: true)]
public class CreateUserCommand : IRequest<User>
{
    [Key("Email")]
    public string Email { get; set; } = string.Empty;
    [Key("FirstName")]
    public string FirstName { get; set; } = string.Empty;
    [Key("LastName")]
    public string LastName { get; set; } = string.Empty;
    [Key("Headline")]
    public string Headline { get; set; } = string.Empty;
    [Key("About")]
    public string About { get; set; } = string.Empty;
    [Key("Location")]
    public string Location { get; set; } = string.Empty;
    [Key("ProfileImageUrl")]
    public string ProfileImageUrl { get; set; } = string.Empty;
}
