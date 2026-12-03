using BackendPlatform.API.AppointmentManagement.Domain.Model.Aggregates;
using BackendPlatform.API.AppointmentManagement.Interfaces.Rest.Resources;

namespace BackendPlatform.API.AppointmentManagement.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming an <see cref="Availability" /> aggregate into an
///     <see cref="AvailabilityResource" />.
/// </summary>
public static class AvailabilityResourceFromEntityAssembler
{
    public static AvailabilityResource ToResourceFromEntity(Availability entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new AvailabilityResource(entity.Id, entity.NutritionistId, entity.Date, entity.StartTime,
            entity.EndTime, entity.IsAvailable);
    }
}
