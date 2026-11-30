using System.Text.Json.Serialization;
using BackendPlatform.API.Iam.Domain.Model.Events;
using BackendPlatform.API.Iam.Domain.Model.ValueObjects;
using BackendPlatform.API.Shared.Domain.Model;
using BackendPlatform.API.Shared.Domain.Model.Aggregates.Internal;

namespace BackendPlatform.API.Iam.Domain.Model.Aggregates;

/**
 * <summary>
 *     The user aggregate
 * </summary>
 * <remarks>
 *     This class is used to represent a user
 * </remarks>
 */
public partial class User : AggregateRoot
{
    public User() : this(string.Empty, string.Empty, "nutritionist")
    {
    }
    
    public User(string username, string passwordHash) : this(username, passwordHash, "nutritionist")
    {
    }

    public User(string username, string passwordHash, string role)
    {
        Username = username;
        PasswordHash = passwordHash;
        Role = NormalizeRole(role);

        if (!string.IsNullOrWhiteSpace(username))
        {
            AddDomainEvent(new UserRegisteredEvent(Id, username));
        }
    }

    public UserId Id { get; }
    public string Username { get; private set; }
    public string Role { get; private set; }

    [JsonIgnore] public string PasswordHash { get; private set; }

    /**
     * <summary>
     *     Update the username
     * </summary>
     * <param name="username">The new username</param>
     * <returns>The updated user</returns>
     */
    public User UpdateUsername(string username)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        Username = username;
        return this;
    }

    /**
     * <summary>
     *     Update the password hash
     * </summary>
     * <param name="passwordHash">The new password hash</param>
     * <returns>The updated user</returns>
     */
    public User UpdatePasswordHash(string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        PasswordHash = passwordHash;
        return this;
    }
    
    public User UpdateRole(string role)
    {
        Role = NormalizeRole(role);
        return this;
    }
    
    private static string NormalizeRole(string role)
    {
        var normalized = (role ?? string.Empty).Trim().ToLowerInvariant();

        if (normalized != "patient" && normalized != "nutritionist")
        {
            throw new ArgumentException("Role must be 'patient' or 'nutritionist'", nameof(role));
        }
        
        return normalized;
    }
}
