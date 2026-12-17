using HospitalSystem.Application.Services;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;
using Moq;
using Xunit;

namespace HospitalSystem.Tests;

public class PatientServiceTests
{
    [Fact]
    public async Task GetAllPatientsAsync_ReturnsAllPatients()
    {
        // Arrange (testovací data bez skutečné databáze – repozitář je nahrazen mockem)
        var mockRepo = new Mock<IRepository<Patient>>();
        var expectedPatients = new List<Patient>
        {
            new Patient { Id = 1, FirstName = "Test", LastName = "User", PersonalNumber = "123456/7890" }
        };
        mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(expectedPatients);
        
        var service = new PatientService(mockRepo.Object);

        // Act (zavoláme testovanou metodu)
        var result = await service.GetAllPatientsAsync();

        // Assert (ověříme výsledek)
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Test", result.First().FirstName);
    }
}