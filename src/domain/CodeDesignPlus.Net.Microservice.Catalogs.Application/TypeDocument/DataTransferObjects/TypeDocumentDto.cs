namespace CodeDesignPlus.Net.Microservice.Catalogs.Application.TypeDocument.DataTransferObjects;

/// <summary>
/// A document type of the catalog: an identity document (citizen ID, passport, tax ID) people and companies are
/// registered with.
/// </summary>
public class TypeDocumentDto : IDtoBase
{
    /// <summary>
    /// The identifier of the document type.
    /// </summary>
    /// <example>c0d0c000-0000-0000-0000-000000000013</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The name of the document type.
    /// </summary>
    /// <example>Cédula de Ciudadanía</example>
    public required string Name { get; set; }

    /// <summary>
    /// What the document is and who uses it.
    /// </summary>
    /// <example>Identity document of Colombian citizens of legal age.</example>
    public required string Description { get; set; }

    /// <summary>
    /// The code of the type in the country's official table; in Colombia, the code of the DIAN.
    /// </summary>
    /// <example>13</example>
    public required string Code { get; set; }

    /// <summary>
    /// Whether the type can be chosen in new forms.
    /// </summary>
    /// <example>true</example>
    public required bool IsActive { get; set; }

    /// <summary>
    /// The country of the type, as an ISO 3166-1 alpha-2 code. May be <c>null</c> on older types.
    /// </summary>
    /// <example>CO</example>
    public string? Country { get; set; }

    /// <summary>
    /// The short name the screens show next to the number. May be <c>null</c> on older types.
    /// </summary>
    /// <example>CC</example>
    public string? Abbreviation { get; set; }
}