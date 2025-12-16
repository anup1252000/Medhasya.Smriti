using Medhasya.Smriti.Domain.Entities;
using MediatR;
using MessagePack;
using System.ComponentModel.DataAnnotations;

namespace Medhasya.Smriti.Application.Users.Commands;

[MessagePackObject(keyAsPropertyName: true)]
public class CreateUserCommand : IRequest<User>
{
    [MessagePack.KeyAttribute("Email")]
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please provide a valid email address")]
    public string Email { get; set; } = string.Empty;

    [MessagePack.KeyAttribute("FirstName")]
    [Required(ErrorMessage = "First name is required")]
    public string FirstName { get; set; } = string.Empty;

    [MessagePack.KeyAttribute("LastName")]
    [Required(ErrorMessage = "Last name is required")]
    public string LastName { get; set; } = string.Empty;

    [MessagePack.KeyAttribute("Headline")]
    public string Headline { get; set; } = string.Empty;

    [MessagePack.KeyAttribute("About")]
    public string About { get; set; } = string.Empty;

    [MessagePack.KeyAttribute("Location")]
    public string Location { get; set; } = string.Empty;

    [MessagePack.KeyAttribute("ProfileImageUrl")]
    public string ProfileImageUrl { get; set; } = string.Empty;
}
