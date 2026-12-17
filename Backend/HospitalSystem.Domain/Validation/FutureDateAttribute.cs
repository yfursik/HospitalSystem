using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Domain.Validation;

// Vlastní validační atribut: ověřuje, že datum leží v budoucnosti
// Vyhodnocuje se automaticky při validaci modelu (ModelState) v ASP.NET Core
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

        // Null nebo hodnota jiného typu než DateTime je považována za neplatnou
        return false;
    }
}