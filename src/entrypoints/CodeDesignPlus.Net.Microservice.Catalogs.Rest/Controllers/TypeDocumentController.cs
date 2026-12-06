using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Catalogs.Application.TypeDocument.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Catalogs.Rest.Controllers;

/// <summary>
/// Document types: the catalog of identity documents of the country (citizen ID, passport, tax ID). In Colombia it is
/// the table of the DIAN, and its code is the one electronic invoices carry.
/// </summary>
/// <remarks>
/// Reading the catalog needs no token; changing it needs one.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Tipos de documento")]
public class TypeDocumentController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the document types.
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. For example, the active types of the form:
    /// <c>filters=isActive=true&amp;orderBy=name</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of document types.</returns>
    [HttpGet]
    [Description("Consultar los tipos de documento")]
    [AllowAnonymous]
    [ProducesResponseType<Pagination<TypeDocumentDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTypeDocuments([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllTypeDocumentQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a document type.
    /// </summary>
    /// <param name="id">The identifier of the document type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The document type.</returns>
    [HttpGet("{id}")]
    [Description("Consultar un tipo de documento por id")]
    [AllowAnonymous]
    [ProducesResponseType<TypeDocumentDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTypeDocumentById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTypeDocumentByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a document type.
    /// </summary>
    /// <remarks>
    /// The type belongs to the country of the deployment. The client generates the identifier, so the request can be
    /// sent again safely after a network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The document type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The document type was created.</returns>
    [HttpPost]
    [Description("Crear un tipo de documento")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateTypeDocument([FromBody] CreateTypeDocumentDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateTypeDocumentCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a document type.
    /// </summary>
    /// <param name="id">The identifier of the document type.</param>
    /// <param name="data">The new data of the document type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The document type was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar un tipo de documento")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateTypeDocument(Guid id, [FromBody] UpdateTypeDocumentDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateTypeDocumentCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a document type.
    /// </summary>
    /// <param name="id">The identifier of the document type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The document type was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar un tipo de documento")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteTypeDocument(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteTypeDocumentCommand(id), cancellationToken);

        return NoContent();
    }
}