namespace CodeDesignPlus.Net.Microservice.Catalogs.Application.TypeDocument.Commands.DeleteTypeDocument;

/// <summary>
/// Deletes a document type.
/// </summary>
/// <param name="Id">The identifier of the document type. <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example></param>
[DtoGenerator]
public record DeleteTypeDocumentCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteTypeDocumentCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
    }
}
