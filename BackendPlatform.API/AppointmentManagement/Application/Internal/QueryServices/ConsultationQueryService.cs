using BackendPlatform.API.AppointmentManagement.Application.QueryServices;
using BackendPlatform.API.AppointmentManagement.Domain.Model.Aggregates;
using BackendPlatform.API.AppointmentManagement.Domain.Model.Queries;
using BackendPlatform.API.AppointmentManagement.Domain.Repositories;

namespace BackendPlatform.API.AppointmentManagement.Application.Internal.QueryServices;

/// <summary>
///     Consultation query service
/// </summary>
/// <param name="consultationRepository">Consultation repository</param>
public class ConsultationQueryService(IConsultationRepository consultationRepository) : IConsultationQueryService
{
    /// <inheritdoc />
    public async Task<Consultation?> Handle(GetConsultationByIdQuery query, CancellationToken cancellationToken)
    {
        return await consultationRepository.FindByIdAsNoTrackingAsync(query.ConsultationId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Consultation>> Handle(GetConsultationsQuery query,
        CancellationToken cancellationToken)
    {
        return await consultationRepository.FindByFilterAsNoTrackingAsync(query.PatientId, query.NutritionistId,
            query.AppointmentId, cancellationToken);
    }
}
