using CodeDesignPlus.Net.Core.Abstractions.Snapshots;

namespace CodeDesignPlus.Net.Microservice.Catalogs.Domain.DomainEvents;

/// <summary>
/// La foto de un tipo de documento: lo que necesita una copia de otro micro que nace después de que existiera, empezando por la de
/// Organización, que con ella arma las listas desplegables de la plantilla de puesta en marcha y valida la carga
/// (pendings/748).
/// </summary>
/// <remarks>
/// La publica el SDK solo cuando una copia la pide al arrancar, dirigida a ella; no sale con cada cambio. El catálogo es
/// de la plataforma, sin copropiedad: la foto viaja con <see cref="Guid.Empty"/> como tenant. Lleva también los borrados,
/// marcados con <see cref="IsDeleted"/>, para que la copia los quite aunque no estuviera escuchando cuando se borraron.
/// </remarks>
/// <param name="aggregateId">El registro del catálogo.</param>
/// <param name="name">El nombre que ve el usuario.</param>
/// <param name="code">El código del tipo de documento (el de la DIAN en Colombia).</param>
/// <param name="isActive">Si está activo.</param>
/// <param name="isDeleted">Si se borró.</param>
/// <param name="eventId">El identificador del evento (opcional).</param>
/// <param name="occurredAt">Cuándo se leyó (opcional).</param>
/// <param name="metadata">Metadatos adicionales (opcional).</param>
[EventKey<TypeDocumentAggregate>(1, "TypeDocumentSnapshotDomainEvent")]
public class TypeDocumentSnapshotDomainEvent(
    Guid aggregateId,
    string name,
    string code,
    bool isActive,
    bool isDeleted,
    Guid? eventId = null,
    Instant? occurredAt = null,
    Dictionary<string, object>? metadata = null
) : SnapshotDomainEvent(aggregateId, Guid.Empty, eventId, occurredAt, metadata)
{
    /// <summary>
    /// El nombre que ve el usuario.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// El código del tipo de documento, el que viaja con el usuario.
    /// </summary>
    public string Code { get; } = code;

    /// <summary>
    /// Si está activo.
    /// </summary>
    public bool IsActive { get; } = isActive;

    /// <summary>
    /// Si se borró: la copia lo quita de sus listas.
    /// </summary>
    public bool IsDeleted { get; } = isDeleted;
}
