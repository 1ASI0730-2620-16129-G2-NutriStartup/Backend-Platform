using BackendPlatform.API.Shared.Domain.Model.Entities;

namespace BackendPlatform.API.AppointmentManagement.Domain.Model.Aggregates;

public partial class Availability : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
