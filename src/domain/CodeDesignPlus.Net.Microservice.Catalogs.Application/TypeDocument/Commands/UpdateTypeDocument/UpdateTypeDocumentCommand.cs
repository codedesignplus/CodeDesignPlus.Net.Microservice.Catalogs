namespace CodeDesignPlus.Net.Microservice.Catalogs.Application.TypeDocument.Commands.UpdateTypeDocument;

/// <summary>
/// Replaces the data of a document type. The country does not change.
/// </summary>
/// <param name="Id">The identifier of the document type. Taken from the route; the value in the body is ignored. <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example></param>
/// <param name="Name">The name of the document type, as people know it. <example>Cédula de Ciudadanía</example></param>
/// <param name="Description">What the document is and who uses it. Optional. <example>Identity document of Colombian citizens of legal age.</example></param>
/// <param name="Code">The code of the type in the country's official table; in Colombia, the code of the DIAN (up to 4 characters). Unique in the catalog; it is stored in upper case. <example>13</example></param>
/// <param name="Abbreviation">The short name the screens show next to the number (up to 10 characters). <example>CC</example></param>
/// <param name="IsActive">Whether the type can be chosen in new forms. Inactive types stay on the records that already use them. <example>true</example></param>
[DtoGenerator]
public record UpdateTypeDocumentCommand(Guid Id, string Name, string? Description, string Code, string Abbreviation, bool IsActive) : ICommand;

/// <summary>
/// Solo validadores corrientes y sin texto propio: el SDK los traduce a los cuatro idiomas con el nombre de la
/// propiedad del comando (regla 35 de Microservices/rules/). Nada de WithMessage, que queda congelado en un idioma.
/// </summary>
public class Validator : AbstractValidator<UpdateTypeDocumentCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Description).MaximumLength(FieldLength.Description);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(4);
        RuleFor(x => x.Abbreviation).NotEmpty().MaximumLength(TypeDocumentAggregate.AbbreviationMaxLength);
    }
}
