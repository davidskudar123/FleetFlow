using Fleet.Application.DTOs.Vehicles;
using Fleet.Application.Exceptions;
using Fleet.Application.Interfaces.Repositories;
using Fleet.Application.Services;
using Fleet.Application.Validators.Vehicles;
using Fleet.Domain.Entities;
using Fleet.Domain.Enums;
using FluentValidation;
using Moq;
using Xunit;

namespace Fleet.UnitTests.Services;

public class VehicleServiceTests
{
    private readonly Mock<IVehicleRepository> _repositoryMock;

    private readonly VehicleService _service;

    private readonly Guid _companyId = Guid.NewGuid();

    public VehicleServiceTests()
    {
        _repositoryMock = new Mock<IVehicleRepository>();

        _service = new VehicleService(_repositoryMock.Object,
            new CreateVehicleValidator(),
            new UpdateVehicleValidator(),
            new VehicleQueryValidator());
    }

    private static CreateVehicleDto CreateValidDto()
    {
        return new CreateVehicleDto
        {
            RegistrationNumber = "KR 123 AB",
            Vin = "WMA06XZZ1BW123456",
            Brand = "MAN",
            Model = "TGX 18.440",
            ProductionYear = 2018,
            Mileage = 750000,
            Type = VehicleType.Truck
        };
    }

    private Vehicle CreateVehicle()
    {
        return new Vehicle
        {
            Id = Guid.NewGuid(),
            CompanyId = _companyId,
            RegistrationNumber = "KR 123 AB",
            Vin = "WMA06XZZ1BW123456",
            Brand = "MAN",
            Model = "TGX 18.440",
            ProductionYear = 2018,
            Mileage = 750000,
            Type = VehicleType.Truck,
            Status = VehicleStatus.Available
        };
    }

    [Fact]
    public async Task CreateAsync_ValidVehicle_ShouldCreateVehicle()
    {
        // Arrange
        var dto = CreateValidDto();

        _repositoryMock.Setup(r =>
            r.RegistrationExistsAsync(
                dto.RegistrationNumber,
                _companyId,
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repositoryMock.Setup(r =>
            r.AddAsync(
                It.IsAny<Vehicle>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateAsync(
            dto, _companyId);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(dto.RegistrationNumber,
            result.RegistrationNumber);

        Assert.Equal(dto.Brand, result.Brand);

        Assert.Equal(VehicleStatus.Available, result.Status);

        _repositoryMock.Verify(r =>
            r.AddAsync(
                It.Is<Vehicle>(v =>
                    v.CompanyId == _companyId &&
                    v.RegistrationNumber == dto.RegistrationNumber),
                It.IsAny<CancellationToken>()),
            Times.Once());

        _repositoryMock.Verify(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task CreateAsync_DuplicateRegistration_ShouldThrowConflict()
    {
        // Arrange
        var dto = CreateValidDto();

        _repositoryMock.Setup(r =>
            r.RegistrationExistsAsync(
                dto.RegistrationNumber,
                _companyId,
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.CreateAsync(dto, _companyId));

        _repositoryMock.Verify(r =>
            r.AddAsync(
                It.IsAny<Vehicle>(),
                It.IsAny<CancellationToken>()),
            Times.Never());

        _repositoryMock.Verify(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task CreateAsync_InvalidVehicle_ShouldThrowValidationException()
    {
        // Arrange
        var dto = CreateValidDto();

        dto.RegistrationNumber = "";

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.CreateAsync(dto, _companyId));

        _repositoryMock.Verify(r =>
            r.AddAsync(
                It.IsAny<Vehicle>(),
                It.IsAny<CancellationToken>()),
            Times.Never());

        _repositoryMock.Verify(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task GetByIdAsync_ExistingVehicle_ShouldReturnVehicle()
    {
        // Arrange
        var vehicle = CreateVehicle();

        _repositoryMock.Setup(r =>
            r.GetByIdAsync(
                vehicle.Id,
                _companyId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicle);

        // Act
        var result = await _service.GetByIdAsync(
            vehicle.Id, _companyId);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(vehicle.Id, result!.Id);

        Assert.Equal(vehicle.RegistrationNumber,
            result.RegistrationNumber);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingVehicle_ShouldReturnNull()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();

        _repositoryMock.Setup(r =>
            r.GetByIdAsync(
                vehicleId,
                _companyId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Vehicle?)null);

        // Act
        var result = await _service.GetByIdAsync(
            vehicleId, _companyId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingVehicle_ShouldReturnTrue()
    {
        // Arrange
        var vehicle = CreateVehicle();

        _repositoryMock.Setup(r =>
            r.GetByIdAsync(
                vehicle.Id,
                _companyId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicle);

        _repositoryMock.Setup(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.DeleteAsync(
            vehicle.Id, _companyId);

        // Assert
        Assert.True(result);

        _repositoryMock.Verify(r =>
            r.Delete(vehicle),
            Times.Once());

        _repositoryMock.Verify(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task DeleteAsync_NonExistingVehicle_ShouldReturnFalse()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();

        _repositoryMock.Setup(r =>
            r.GetByIdAsync(
                vehicleId,
                _companyId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Vehicle?)null);

        // Act
        var result = await _service.DeleteAsync(
            vehicleId, _companyId);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(r =>
            r.Delete(It.IsAny<Vehicle>()),
            Times.Never());

        _repositoryMock.Verify(r =>
            r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never());
    }
}