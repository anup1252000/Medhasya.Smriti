using System;

namespace Medhasya.Smriti.Domain.Entities;

public static class EntityFactory
{
    public static User CreateUser(string email, string firstName, string lastName, string? headline = null, string? about = null, string? location = null, string? profileImageUrl = null)
    {
        return new User(email, firstName, lastName, headline, about, location, profileImageUrl);
    }
}