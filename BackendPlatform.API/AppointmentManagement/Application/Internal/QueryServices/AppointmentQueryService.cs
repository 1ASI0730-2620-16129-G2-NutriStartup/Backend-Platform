using BackendPlatform.API.AppointmentManagement.Application.QueryServices;
using BackendPlatform.API.AppointmentManagement.Domain.Model.Aggregates;
using BackendPlatform.API.AppointmentManagement.Domain.Model.Queries;
using BackendPlatform.API.AppointmentManagement.Domain.Model.ValueObjects;
using BackendPlatform.API.AppointmentManagement.Domain.Repositories;

namespace BackendPlatform.API.AppointmentManagement.Application.Internal.QueryServices;

/// <summary>
///     Appointment query service
/// </summary>
/// <param name="appointmentRepository">Appointment repository</param>
public class AppointmentQueryService(IAppointmentRepository appointmentRepository) : IAppointmentQueryService
{
    /// <inheritdoc />
    public async Task<Appointment?> Handle(GetAppointmentByIdQuery query, CancellationToken cancellationToken)
    {
        return await appointmentRepository.FindByIdAsNoTrackingAsync(query.AppointmentId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Appointment>> Handle(GetAppointmentsQuery query,
        CancellationToken cancellationToken)
    {
        return await appointmentRepository.FindByFilterAsNoTrackingAsync(query.PatientId, query.NutritionistId,
            query.Status, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AppointmentMetrics> Handle(GetAppointmentMetricsQuery query,
        CancellationToken cancellationToken)
    {
        var appointments = await appointmentRepository.FindByFilterAsNoTrackingAsync(null, query.NutritionistId,
            null, cancellationToken);
        return AppointmentMetrics.From(appointments);
    }
}
