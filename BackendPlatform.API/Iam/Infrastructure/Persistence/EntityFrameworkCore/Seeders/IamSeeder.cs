using BackendPlatform.API.Iam.Application.CommandServices;
using BackendPlatform.API.Iam.Domain.Model.Aggregates;
using BackendPlatform.API.Iam.Domain.Model.Commands;
using BackendPlatform.API.Iam.Domain.Repositories;
using BackendPlatform.API.Shared.Domain.Repositories;

namespace BackendPlatform.API.Iam.Infrastructure.Persistence.EntityFrameworkCore.Seeders;

public sealed class IamSeeder(IUserRepository userRepository,IUserCommandService userCommandService, IUnitOfWork unitOfWork)
{
    public async Task<(string PatientUserId, string NutritionistUserId)> SeedAsync(CancellationToken cancellationToken = default)
    {
        var patient = await EnsureUserAsync( "alejandro.vilchez@gmail.com", "paciente123", "patient", cancellationToken);
        var nutritionist = await EnsureUserAsync( "gabrielvilchezvite@gmail.com", "nutricionista123", "nutritionist", cancellationToken);
        
        return (patient.Id.ToString(),nutritionist.Id.ToString());
    }

    private async Task<User> EnsureUserAsync(string username, string password, string role, CancellationToken cancellationToken)
    {
        var existingUser = await userRepository.FindByUsernameAsync(username,cancellationToken);

        if (existingUser is not null)
        {
            if (existingUser.Role != role)
            {
                existingUser.UpdateRole(role);
                userRepository.Update(existingUser);
                await unitOfWork.CompleteAsync(cancellationToken);
            }

            return existingUser;
        }

        var result = await userCommandService.Handle(new SignUpCommand(username, password, role),cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            throw new InvalidOperationException($"Could not create user '{username}': {result.Message}");
        }

        return result.Value;
    }
}