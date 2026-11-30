namespace BackendPlatform.API.Iam.Interfaces.Rest.Resources;

public record AuthenticatedUserResource(int Id, string Username, string Role, string Token);
