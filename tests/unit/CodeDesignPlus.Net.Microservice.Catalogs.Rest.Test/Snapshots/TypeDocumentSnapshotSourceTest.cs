using CodeDesignPlus.Net.Core.Abstractions.Snapshots;
using CodeDesignPlus.Net.ValueObjects.Common;
using CodeDesignPlus.Net.Microservice.Catalogs.Rest.Snapshots;
using CodeDesignPlus.Net.Microservice.Catalogs.Domain;
using CodeDesignPlus.Net.Microservice.Catalogs.Domain.DomainEvents;
using CodeDesignPlus.Net.Microservice.Catalogs.Domain.Repositories;
using Xunit;

namespace CodeDesignPlus.Net.Microservice.Catalogs.Rest.Test.Snapshots;

/// <summary>
/// La foto de los tipos de documento que piden las copias al arrancar: con ella Organización arma la plantilla de puesta en marcha y
/// valida la carga (pendings/748).
/// </summary>
public class TypeDocumentSnapshotSourceTest
{
    /// <summary>
    /// Las copias piden la foto por esta clave (agregado y evento); si cambia, la petición no la contesta nadie.
    /// </summary>
    [Fact]
    public void SnapshotKey_TypeDocumentSnapshotDomainEvent_IsTheOneTheCopiesRequest()
    {
        // Act
        var key = SnapshotKey.Of(typeof(TypeDocumentSnapshotDomainEvent));

        // Assert
        Assert.Equal(new SnapshotKey(null, "TypeDocumentAggregate", "TypeDocumentSnapshotDomainEvent"), key);
    }

    /// <summary>
    /// La foto lleva el nombre que la plantilla pone en su lista desplegable.
    /// </summary>
    [Fact]
    public void TakeSnapshot_ActiveTypeDocument_CarriesItsName()
    {
        // Arrange
        var item = New();

        // Act
        var snapshot = item.TakeSnapshot();

        // Assert
        Assert.Equal((item.Id, "Cédula de ciudadanía", "13", true, false), (snapshot.AggregateId, snapshot.Name, snapshot.Code, snapshot.IsActive, snapshot.IsDeleted));
    }

    /// <summary>
    /// Un registro borrado sigue en la foto, marcado: así la copia lo quita aunque no estuviera escuchando al borrarse.
    /// </summary>
    [Fact]
    public void TakeSnapshot_DeletedTypeDocument_CarriesIsDeleted()
    {
        // Arrange
        var item = New();
        item.Delete(Guid.NewGuid());

        // Act
        var snapshot = item.TakeSnapshot();

        // Assert
        Assert.True(snapshot.IsDeleted);
    }

    /// <summary>
    /// El catálogo es de la plataforma: la foto viaja sin copropiedad.
    /// </summary>
    [Fact]
    public void TakeSnapshot_AnyTypeDocument_TravelsWithoutTenant()
    {
        // Act
        var snapshot = New().TakeSnapshot();

        // Assert
        Assert.Equal(Guid.Empty, snapshot.Tenant);
    }

    /// <summary>
    /// La foto la publica el SDK dirigida a quien la pidió: no puede salir también a todos los consumidores en vivo.
    /// </summary>
    [Fact]
    public void TakeSnapshot_AnyTypeDocument_DoesNotAddItToTheAggregateEvents()
    {
        // Arrange
        var item = New();
        item.GetAndClearEvents();

        // Act
        item.TakeSnapshot();

        // Assert
        Assert.Empty(item.GetAndClearEvents());
    }

    /// <summary>
    /// Cada registro de la página sale en la foto, también el borrado.
    /// </summary>
    [Fact]
    public async Task GetPageAsync_PageWithADeletedTypeDocument_ReturnsOneSnapshotEach()
    {
        // Arrange
        var deleted = New();
        deleted.Delete(Guid.NewGuid());
        var items = new List<TypeDocumentAggregate> { New(), deleted };
        var repository = new Mock<ITypeDocumentRepository>();
        repository.Setup(x => x.GetSnapshotPageAsync(2, 100, It.IsAny<CancellationToken>())).ReturnsAsync(items);

        // Act
        var page = await new TypeDocumentSnapshotSource(repository.Object).GetPageAsync(Guid.NewGuid(), 2, 100, CancellationToken.None);

        // Assert
        Assert.Equal(items.Select(x => (x.Id, x.IsDeleted)), page.Select(x => (x.AggregateId, x.IsDeleted)));
    }

    private static TypeDocumentAggregate New() => TypeDocumentAggregate.Create(Guid.NewGuid(), "Cédula de ciudadanía", null, "13", "CC", "CO", true, Guid.NewGuid());
}
