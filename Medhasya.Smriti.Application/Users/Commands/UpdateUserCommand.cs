using MediatR;
using MessagePack;
using System.ComponentModel.DataAnnotations;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Users.Commands;

[MessagePackObject(keyAsPropertyName: true)]
public class UpdateUserCommand : IRequest<User>
{
    [Required]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please provide a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name is required")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    public string LastName { get; set; } = string.Empty;

    public string Headline { get; set; } = string.Empty;

    public string About { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string ProfileImageUrl { get; set; } = string.Empty;
}