using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using ez_loganAPI.Models;

namespace ez_loganAPI.Dtos;

public class RegisterRequest : IValidatableObject
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "El nombre solo puede contener letras")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Los apellidos deben tener entre 2 y 100 caracteres")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "Los apellidos solo pueden contener letras")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo de documento es obligatorio")]
    public DocumentType DocumentType { get; set; }

    [Required(ErrorMessage = "El número de documento es obligatorio")]
    public string DocumentNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debes confirmar la contraseña")]
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Document number format rules by type (Peru).
        var (pattern, message) = DocumentType switch
        {
            DocumentType.DNI => (@"^\d{8}$", "El DNI debe tener exactamente 8 dígitos numéricos"),
            DocumentType.RUC => (@"^\d{11}$", "El RUC debe tener exactamente 11 dígitos numéricos"),
            DocumentType.ForeignResidentCard => (@"^[A-Za-z0-9]{9}$", "El carné de extranjería debe tener 9 caracteres alfanuméricos"),
            DocumentType.Passport => (@"^[A-Za-z0-9]{6,12}$", "El pasaporte debe tener entre 6 y 12 caracteres alfanuméricos"),
            _ => (null, null)
        };

        if (pattern is not null && !string.IsNullOrWhiteSpace(DocumentNumber) &&
            !Regex.IsMatch(DocumentNumber, pattern))
        {
            yield return new ValidationResult(message, new[] { nameof(DocumentNumber) });
        }

        // Weak password: require at least one letter and one digit.
        if (!string.IsNullOrEmpty(Password) &&
            !(Regex.IsMatch(Password, @"[A-Za-z]") && Regex.IsMatch(Password, @"\d")))
        {
            yield return new ValidationResult(
                "La contraseña debe incluir al menos una letra y un número",
                new[] { nameof(Password) });
        }
    }
}
