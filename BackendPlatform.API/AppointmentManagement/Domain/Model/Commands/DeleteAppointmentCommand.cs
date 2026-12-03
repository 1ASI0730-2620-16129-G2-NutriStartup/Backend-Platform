using BackendPlatform.API.AppointmentManagement.Domain.Model.ValueObjects;

namespace BackendPlatform.API.AppointmentManagement.Domain.Model.Commands;

/// <summary>
///     Command to remove a cancelled appointment from the agenda.
/// </summary>
/// <param name="AppointmentId">The appointment to delete.</param>
public record DeleteAppointmentCommand(AppointmentId AppointmentId)
{
    public DeleteAppointmentCommand(int appointmentId) : this(new AppointmentId(appointmentId))
    {
    }
}
