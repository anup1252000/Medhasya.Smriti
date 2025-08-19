using Medhasya.Smriti.Domain.Entities;
using MediatR;

namespace Medhasya.Smriti.Application.Users.Commands;

public class CreateUserCommand : IRequest<User>
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;
    public string About { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string ProfileImageUrl { get; set; } = string.Empty;
}
