using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BackendPlatform.API.AppointmentManagement.Interfaces.Rest.Converters;

namespace BackendPlatform.API.AppointmentManagement.Interfaces.Rest.Resources;

/// <summary>
///     Cancel appointment resource for REST API
/// </summary>
/// <param name="Reason">The optional reason of the cancellation</param>
public record CancelAppointmentResource([property: MaxLength(500)] string? Reason);
