using BackendPlatform.API.AppointmentManagement.Domain.Model.Commands;
using BackendPlatform.API.AppointmentManagement.Interfaces.Rest.Resources;

namespace BackendPlatform.API.AppointmentManagement.Interfaces.Rest.Transform;

/// <summary>
///     Assembler responsible for transforming a <see cref="RegisterConsultationResource" /> into a
///     <see cref="RegisterConsultationCommand" />.
/// </summary>
public static class RegisterConsultationCommandFromResourceAssembler
{
    public static RegisterConsultationCommand ToCommandFromResource(RegisterConsultationResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new RegisterConsultationCommand(resource.AppointmentId, resource.Notes, resource.Recommendations,
            resource.Date, resource.FollowUpDate);
    }
}
