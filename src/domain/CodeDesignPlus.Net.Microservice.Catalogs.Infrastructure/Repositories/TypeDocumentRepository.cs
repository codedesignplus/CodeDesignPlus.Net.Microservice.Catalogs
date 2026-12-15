
namespace CodeDesignPlus.Net.Microservice.Catalogs.Infrastructure.Repositories;

public class TypeDocumentRepository(IServiceProvider serviceProvider, IOptions<MongoOptions> mongoOptions, ILogger<TypeDocumentRepository> logger)

    : RepositoryBase(serviceProvider, mongoOptions, logger), ITypeDocumentRepository
{
    public Task<bool> ExistsCodeAsync(string code, Guid exceptId, CancellationToken cancellationToken)
    {
        var normalized = TypeDocumentAggregate.NormalizeCode(code);
        var filter = Builders<TypeDocumentAggregate>.Filter.And(
            Builders<TypeDocumentAggregate>.Filter.Eq(x => x.Code, normalized),
            Builders<TypeDocumentAggregate>.Filter.Ne(x => x.Id, exceptId));

        return GetCollection<TypeDocumentAggregate>().Find(filter).AnyAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> CreateIfAbsentAsync(TypeDocumentAggregate typeDocument, CancellationToken cancellationToken)
    {
        try
        {
            await CreateAsync(typeDocument, cancellationToken);

            return true;
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    /// <inheritdoc/>
    public Task<List<TypeDocumentAggregate>> GetSnapshotPageAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        // Van también los borrados, marcados: la copia los quita de sus listas aunque no estuviera escuchando al borrarse.
        return GetCollection<TypeDocumentAggregate>()
            .Find(Builders<TypeDocumentAggregate>.Filter.Empty)
            .SortBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);
    }
}
