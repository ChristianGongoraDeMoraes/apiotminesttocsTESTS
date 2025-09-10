using apiotminesttocs.src.domain.recados.dto;
using apiotminesttocs.src.domain.recados.mapper;
using apiotminesttocs.src.domain.recados.models;
using apiotminesttocs.src.domain.recados.service;
using apiotminesttocs.src.infra.interfaces.irecados.irepository;
using AutoFixture;
using Moq;

namespace MyApp.Tests.src.recado.recadoService;

public class RecadoServiceTest
{
    private Mock<IRecadoRepository> _recadoRepositoryMock;
    private Fixture _fixture;
    private RecadoService _recadoService;

    public RecadoServiceTest()
    {
        _fixture = new Fixture();
        _recadoRepositoryMock = new Mock<IRecadoRepository>();
    }

    [Fact]
    public async Task RecadoRepositoryFindOneTest()
    {
        // Arrange
        int id = 1;

        var recado = _fixture.Create<Recado>();
        _recadoRepositoryMock.Setup(repo => repo.findOne(id)).ReturnsAsync(recado);

        _recadoService = new RecadoService(_recadoRepositoryMock.Object);

        // Act
        var result = await _recadoService.findOne(id);

        // Assert
        Assert.Equal(recado.Id, result.Id);
        Assert.Equal(recado.Texto, result.Texto);
        Assert.Equal(recado.Sender, result.Sender);
        Assert.Equal(recado.Receiver, result.Receiver);
        Assert.Equal(recado.Lido, result.Lido);
        Assert.Equal(recado.Data, result.Data);
    }

    [Fact]
    public async Task RecadoRepositoryFindAllTest()
    {
        // Arrange
        var recadosList = _fixture.CreateMany<Recado>(3).ToList();
        _recadoRepositoryMock.Setup(repo => repo.findAll()).ReturnsAsync(recadosList);

        _recadoService = new RecadoService(_recadoRepositoryMock.Object);

        // Act
        var result = await _recadoService.findAll();

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task RecadoRepositoryDeleteTest()
    {
        // Arrange
        int id = 1;

        _recadoRepositoryMock.Setup(repo => repo.remove(id)).ReturnsAsync(true);

        _recadoService = new RecadoService(_recadoRepositoryMock.Object);

        // Act
        var result = await _recadoService.remove(id);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task RecadoRepositoryUpdateTest()
    {
        // Arrange
        var recado = _fixture.Create<Recado>();
        var recadoReq = recado.ToUpdateRecadoRequestDto();

        _recadoRepositoryMock.Setup(repo => repo.update(recado.Id, It.IsAny<Recado>())).ReturnsAsync(recado);

        _recadoService = new RecadoService(_recadoRepositoryMock.Object);

        // Act
        var result = await _recadoService.update(recado.Id, recadoReq);

        // Assert
        Assert.Equal(recado.Id, result.Id);
        Assert.Equal(recado.Texto, result.Texto);
        Assert.Equal(recado.Sender, result.Sender);
        Assert.Equal(recado.SenderId, result.SenderId);
        Assert.Equal(recado.Receiver, result.Receiver);
        Assert.Equal(recado.ReceiverId, result.ReceiverId);
        Assert.Equal(recado.Lido, result.Lido);
        Assert.Equal(recado.Data, result.Data);
    }

    [Fact]
    public async Task RecadoRepositorySaveTest()
    {
        // Arrange
        var recado = _fixture.Create<Recado>();
        var recadoReq = recado.ToSaveRecadoRequestDto();

        _recadoRepositoryMock.Setup(repo => repo.save(It.IsAny<Recado>())).ReturnsAsync(recado);

        _recadoService = new RecadoService(_recadoRepositoryMock.Object);

        // Act
        var result = await _recadoService.save(recadoReq);

        // Assert
        Assert.Equal(recado.Texto, result.Texto);
        Assert.Equal(recado.Sender, result.Sender);
        Assert.Equal(recado.SenderId, result.SenderId);
        Assert.Equal(recado.Receiver, result.Receiver);
        Assert.Equal(recado.ReceiverId, result.ReceiverId);
        Assert.Equal(recado.Lido, result.Lido);
        Assert.Equal(recado.Data, result.Data);
    }

    [Fact]
    public async Task RecadoRepositorySaveTestBadEnding()
    {
        // Arrange
        var recado = _fixture.Create<Recado>();
        var recadoReq = recado.ToSaveRecadoRequestDto();

        _recadoRepositoryMock.Setup(repo => repo.save(It.IsAny<Recado>())).ReturnsAsync((Recado?)null);

        _recadoService = new RecadoService(_recadoRepositoryMock.Object);

        // Act
        var result = await _recadoService.save(recadoReq);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RecadoRepositoryUpdateTestBadEnding()
    {
        // Arrange
        var recado = _fixture.Create<Recado>();
        var recadoReq = recado.ToUpdateRecadoRequestDto();

        _recadoRepositoryMock.Setup(repo => repo.update(recado.Id, It.IsAny<Recado>())).ReturnsAsync((Recado?)null);

        _recadoService = new RecadoService(_recadoRepositoryMock.Object);

        // Act
        var result = await _recadoService.update(recado.Id, recadoReq);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task RecadoRepositoryDeleteTestBadEnding()
    {
        // Arrange
        int id = 1;

        _recadoRepositoryMock.Setup(repo => repo.remove(id)).ReturnsAsync(false);

        _recadoService = new RecadoService(_recadoRepositoryMock.Object);

        // Act
        var result = await _recadoService.remove(id);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task RecadoRepositoryFindOneTestBadEnding()
    {
        // Arrange
        int id = 1;

        var recado = _fixture.Create<Recado>();
        _recadoRepositoryMock.Setup(repo => repo.findOne(id)).ReturnsAsync((Recado?)null);

        _recadoService = new RecadoService(_recadoRepositoryMock.Object);

        // Act
        var result = await _recadoService.findOne(id);

        // Assert
        Assert.Null(result);
    }
}
