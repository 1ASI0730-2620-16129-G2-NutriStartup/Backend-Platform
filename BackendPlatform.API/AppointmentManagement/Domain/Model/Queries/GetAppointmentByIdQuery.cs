using BackendPlatform.API.AppointmentManagement.Domain.Model.ValueObjects;

namespace BackendPlatform.API.AppointmentManagement.Domain.Model.Queries;

/// <summary>
///     Query to get an appointment by its id.
/// </summary>
/// <param name="AppointmentId">The id of the appointment.</param>
public record GetAppointmentByIdQuery(AppointmentId AppointmentId)
{
    public GetAppointmentByIdQuery(int appointmentId) : this(new AppointmentId(appointmentId))
    {
    }
}
