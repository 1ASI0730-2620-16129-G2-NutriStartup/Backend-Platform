using BackendPlatform.API.AppointmentManagement.Domain.Model.Commands;
using BackendPlatform.API.AppointmentManagement.Interfaces.Rest.Resources;

namespace BackendPlatform.API.AppointmentManagement.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="CancelAppointmentResource" /> (optional) into a
///     <see cref="CancelAppointmentCommand" />.
/// </summary>
public static class CancelAppointmentCommandFromResourceAssembler
{
    public static CancelAppointmentCommand ToCommandFromResource(CancelAppointmentResource? resource,
        int appointmentId)
    {
        return new CancelAppointmentCommand(appointmentId, resource?.Reason);
    }
}
