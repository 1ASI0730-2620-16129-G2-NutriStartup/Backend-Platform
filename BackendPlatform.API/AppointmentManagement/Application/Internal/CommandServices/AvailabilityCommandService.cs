using BackendPlatform.API.AppointmentManagement.Application.CommandServices;
using BackendPlatform.API.AppointmentManagement.Domain.Model;
using BackendPlatform.API.AppointmentManagement.Domain.Model.Aggregates;
using BackendPlatform.API.AppointmentManagement.Domain.Model.Commands;
using BackendPlatform.API.AppointmentManagement.Domain.Model.Errors;
using BackendPlatform.API.AppointmentManagement.Domain.Model.ValueObjects;
using BackendPlatform.API.AppointmentManagement.Domain.Repositories;
using BackendPlatform.API.Shared.Application.Model;
using BackendPlatform.API.Shared.Domain.Repositories;

namespace BackendPlatform.API.AppointmentManagement.Application.Internal.CommandServices;

/// <summary>
///     Availability command service
/// </summary>
/// <param name="availabilityRepository">Availability repository</param>
/// <param name="unitOfWork">Unit of work</param>
public class AvailabilityCommandService(
    IAvailabilityRepository availabilityRepository,
    IUnitOfWork unitOfWork)
    : IAvailabilityCommandService
{
    /// <inheritdoc />
    public async Task<Result<Availability>> Handle(PublishAvailabilityCommand command,
        CancellationToken cancellationToken)
    {
        var slot = new TimeSlot(command.Date, command.StartTime, command.EndTime);
        if (!slot.IsValid)
            return Result<Availability>.Failure(AppointmentManagementErrors.InvalidTimeSlot,
                AppointmentManagementError.InvalidTimeSlot);

        if (await availabilityRepository.ExistsOverlappingAsync(command.NutritionistId, slot, cancellationToken))
            return Result<Availability>.Failure(AppointmentManagementErrors.AvailabilityOverlap,
                AppointmentManagementError.AvailabilityOverlap);

        var availability = new Availability(command);
        await availabilityRepository.AddAsync(availability, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Availability>.Success(availability);
    }
}
