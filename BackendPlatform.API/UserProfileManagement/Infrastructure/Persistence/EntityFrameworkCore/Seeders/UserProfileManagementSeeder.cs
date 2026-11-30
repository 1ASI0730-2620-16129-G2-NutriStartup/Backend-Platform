using BackendPlatform.API.Shared.Domain.Repositories;
using BackendPlatform.API.UserProfileManagement.Domain.Model.Aggregates;
using BackendPlatform.API.UserProfileManagement.Domain.Repositories;

namespace BackendPlatform.API.UserProfileManagement.Infrastructure.Persistence.EntityFrameworkCore.Seeders;

public sealed class UserProfileManagementSeeder(IPatientProfileRepository patientProfileRepository,INutritionistProfileRepository nutritionistProfileRepository,IUnitOfWork unitOfWork)
{
    public async Task SeedAsync(string patientUserId,string nutritionistUserId,CancellationToken cancellationToken = default)
    {
        await EnsurePatientProfileAsync(patientUserId,cancellationToken);

        await EnsureNutritionistProfileAsync(nutritionistUserId,cancellationToken);
    }

    private async Task EnsurePatientProfileAsync(string userId,CancellationToken cancellationToken)
    {
        var profile = await patientProfileRepository.FindByUserIdAsync(userId, cancellationToken);

        if (profile is null)
        {
            profile = new PatientProfile(userId, "Ian", "Figueroa", 23, "M", 85m, 1.79m);

            await patientProfileRepository.AddAsync(profile, cancellationToken);

            await unitOfWork.CompleteAsync(cancellationToken);
            
            profile = await patientProfileRepository.FindByUserIdAsync(userId, cancellationToken) ?? throw new InvalidOperationException("Could not load the demo patient profile.");
        }

        var hasChanges = false;

        if (!profile.Goals.Any(goal => goal.Type == "Perder grasa corporal"))
        {
            profile.AddGoal( "Perder grasa corporal", 81m, new DateOnly(2026, 11, 9), "Pendiente");

            hasChanges = true;
        }

        if (!profile.Preferences.Any(preference => preference.DietaryPreferences == "Alimentos bajos en carbohidratos"))
        {
            profile.AddPreference("Alimentos bajos en carbohidratos", "Carne de res y pollo, huevo hervido, fresa y palta");

            hasChanges = true;
        }

        if (!profile.Restrictions.Any(restriction => restriction.Type == "Alergia hacia mariscos" && restriction.Description == "Alergia a cangrejos y langostas"))
        {
            profile.AddRestriction("Alergia hacia mariscos", "Alergia a cangrejos y langostas");

            hasChanges = true;
        }

        if (hasChanges)
            await unitOfWork.CompleteAsync(cancellationToken);
    }

    private async Task EnsureNutritionistProfileAsync(string userId,CancellationToken cancellationToken)
    {
        var existingProfile = await nutritionistProfileRepository.FindByUserIdAsync(userId, cancellationToken);

        if (existingProfile is not null)
            return;

        var profile = new NutritionistProfile(userId, "Especialidad Prueba", 3);

        await nutritionistProfileRepository.AddAsync(profile, cancellationToken);

        await unitOfWork.CompleteAsync(cancellationToken);
    }
}