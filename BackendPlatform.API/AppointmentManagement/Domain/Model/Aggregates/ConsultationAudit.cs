using BackendPlatform.API.Shared.Domain.Model.Entities;

namespace BackendPlatform.API.AppointmentManagement.Domain.Model.Aggregates;

public partial class Consultation : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
