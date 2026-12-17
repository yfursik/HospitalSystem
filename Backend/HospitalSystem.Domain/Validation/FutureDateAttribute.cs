using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Domain.Validation;

// Собственный атрибут валидации: проверяет, что дата находится в будущем
public class FutureDateAttribute : ValidationAttribute
{
    public FutureDateAttribute()
    {
        ErrorMessage = "Appointment date must be in the future.";
    }

    public override bool IsValid(object? value)
    {
        if (value is DateTime date)
        {
            return date > DateTime.Now;
        }

        return false;
    }
}