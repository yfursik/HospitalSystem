using HospitalSystem.Application.Services;
using HospitalSystem.Domain.Entities;
using HospitalSystem.Domain.Interfaces;
using Moq;
using Xunit;

namespace HospitalSystem.Tests;

public class AppointmentServiceTests
{
    // Pomocná metoda: vrátí nejbližší budoucí zadaný den v týdnu, aby testy neselhávaly podle aktuálního data
    private static DateTime GetNextDayOfWeek(DayOfWeek day, int hour)
    {
        var date = DateTime.Today.AddDays(1);
        while (date.DayOfWeek != day)
            date = date.AddDays(1);

        return new DateTime(date.Year, date.Month, date.Day, hour, 0, 0);
    }

    [Fact]
    public async Task CreateAppointmentAsync_CreatesAppointment_WhenValid()
    {
        // Arrange (příprava: mock repozitáře simuluje prázdnou tabulku návštěv)
        var mockRepo = new Mock<IRepository<Appointment>>();
        mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Appointment>());
        var service = new AppointmentService(mockRepo.Object);

        var appointment = new Appointment
        {
            DoctorId = 1,
            PatientId = 1,
            AppointmentDate = GetNextDayOfWeek(DayOfWeek.Monday, 10),
            Reason = "Checkup"
        };

        // Act (provedení)
        var result = await service.CreateAppointmentAsync(appointment);

        // Assert (ověření: návštěva byla vrácena a metoda AddAsync byla zavolána právě jednou)
        Assert.NotNull(result);
        mockRepo.Verify(r => r.AddAsync(appointment), Times.Once);
    }

    [Fact]
    public async Task CreateAppointmentAsync_ThrowsException_WhenDateIsInPast()
    {
        // Arrange (termín v minulosti)
        var mockRepo = new Mock<IRepository<Appointment>>();
        var service = new AppointmentService(mockRepo.Object);

        var appointment = new Appointment
        {
            DoctorId = 1,
            PatientId = 1,
            AppointmentDate = DateTime.Now.AddDays(-1)
        };

        // Act & Assert (očekáváme výjimku z obchodní logiky)
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAppointmentAsync(appointment));
    }

    [Fact]
    public async Task CreateAppointmentAsync_ThrowsException_WhenDateIsWeekend()
    {
        // Arrange (termín připadá na sobotu)
        var mockRepo = new Mock<IRepository<Appointment>>();
        var service = new AppointmentService(mockRepo.Object);

        var appointment = new Appointment
        {
            DoctorId = 1,
            PatientId = 1,
            AppointmentDate = GetNextDayOfWeek(DayOfWeek.Saturday, 10)
        };

        // Act & Assert (o víkendu se objednat nelze)
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAppointmentAsync(appointment));
    }

    [Fact]
    public async Task CreateAppointmentAsync_ThrowsException_WhenDoctorIsBusy()
    {
        // Arrange (simulujeme, že lékař je v tomto čase už obsazený)
        var slot = GetNextDayOfWeek(DayOfWeek.Tuesday, 11);
        var existing = new List<Appointment>
        {
            new Appointment { Id = 1, DoctorId = 1, PatientId = 2, AppointmentDate = slot }
        };

        var mockRepo = new Mock<IRepository<Appointment>>();
        mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(existing);
        var service = new AppointmentService(mockRepo.Object);

        var newAppointment = new Appointment
        {
            DoctorId = 1,
            PatientId = 3,
            AppointmentDate = slot
        };

        // Act & Assert (stejný lékař a stejný čas = kolize)
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAppointmentAsync(newAppointment));
    }
}