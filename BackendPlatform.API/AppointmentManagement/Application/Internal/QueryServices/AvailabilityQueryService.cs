using BackendPlatform.API.AppointmentManagement.Application.QueryServices;
using BackendPlatform.API.AppointmentManagement.Domain.Model.Aggregates;
using BackendPlatform.API.AppointmentManagement.Domain.Model.Queries;
using BackendPlatform.API.AppointmentManagement.Domain.Repositories;

namespace BackendPlatform.API.AppointmentManagement.Application.Internal.QueryServices;

/// <summary>
///     Availability query service
/// </summary>
/// <param name="availabilityRepository">Availability repository</param>
public class AvailabilityQueryService(IAvailabilityRepository availabilityRepository) : IAvailabilityQueryService
{
    /// <inheritdoc />
    public async Task<Availability?> Handle(GetAvailabilityByIdQuery query, CancellationToken cancellationToken)
    {
        return await availabilityRepository.FindByIdAsNoTrackingAsync(query.AvailabilityId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Availability>> Handle(GetAvailabilitiesQuery query,
        CancellationToken cancellationToken)
    {
        return await availabilityRepository.FindByFilterAsNoTrackingAsync(query.NutritionistId, query.Date,
            query.OnlyAvailable, cancellationToken);
    }
}
