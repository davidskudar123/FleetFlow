using Fleet.Application.DTOs.VehicleDocuments;
using Fleet.Application.Exceptions;
using Fleet.Application.Interfaces.Repositories;
using Fleet.Application.Services;
using Fleet.Application.Validators.VehicleDocuments;
using Fleet.Domain.Entities;
using Fleet.Domain.Enums;
using Moq;
using Xunit;

namespace Fleet.UnitTests.Services;

public class VehicleDocumentServiceTests
{
    private readonly Mock<IVehicleDocumentRepository> _documentRepositoryMock = new();

    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock = new();

    private readonly VehicleDocumentService _service;

    private readonly Guid _companyId = Guid.NewGuid();

    public VehicleDocumentServiceTests()
    {
        _service = new VehicleDocumentService(
            _documentRepositoryMock.Object,
            _vehicleRepositoryMock.Object,
            new SaveVehicleDocumentValidator(),
            new ExpiringDocumentQueryValidator());
    }

    private static SaveVehicleDocumentDto CreateValidDto()
    {
        return new SaveVehicleDocumentDto
        {
            Type = VehicleDocumentType.Registration,
            DocumentNumber = "REG-001",
            IssueDate = new DateOnly(2026, 1, 1),
            ExpiryDate = new DateOnly(2027, 1, 1)
        };
    }

    [Fact]
    public async Task CreateAsync_ExistingVehicle_ShouldCreateDocument()
    {
        // Arrange
        var vehicle = new Vehicle
        {
            Id = Guid.NewGuid(),
            CompanyId = _companyId
        };

        var dto = CreateValidDto();

        _vehicleRepositoryMock.Setup(r =>
            r.GetByIdAsync(
                vehicle.Id,
                _companyId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicle);

        _documentRepositoryMock.Setup(r =>
            r.AddAsync(
                It.IsAny<VehicleDocument>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _documentRepositoryMock.Setup(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateAsync(
            vehicle.Id, dto, _companyId);

        // Assert
        Assert.Equal(vehicle.Id, result.VehicleId);

        Assert.Equal(dto.Type, result.Type);

        Assert.Equal(dto.ExpiryDate, result.ExpiryDate);

        _documentRepositoryMock.Verify(r =>
            r.AddAsync(
                It.Is<VehicleDocument>(d =>
                    d.VehicleId == vehicle.Id &&
                    d.ExpiryDate == dto.ExpiryDate),
                It.IsAny<CancellationToken>()),
            Times.Once());

        _documentRepositoryMock.Verify(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task CreateAsync_NonExistingVehicle_ShouldThrowNotFound()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();

        var dto = CreateValidDto();

        _vehicleRepositoryMock.Setup(r =>
            r.GetByIdAsync(
                vehicleId,
                _companyId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Vehicle?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.CreateAsync(
                vehicleId, dto, _companyId));

        _documentRepositoryMock.Verify(r =>
            r.AddAsync(
                It.IsAny<VehicleDocument>(),
                It.IsAny<CancellationToken>()),
            Times.Never());

        _documentRepositoryMock.Verify(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingDocument_ShouldThrowNotFound()
    {
        // Arrange
        var documentId = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();

        _documentRepositoryMock.Setup(r =>
            r.GetByIdAsync(
                documentId,
                vehicleId,
                _companyId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((VehicleDocument?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.GetByIdAsync(
                documentId,
                vehicleId,
                _companyId));
    }
}