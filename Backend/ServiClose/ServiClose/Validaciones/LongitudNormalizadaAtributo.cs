using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ServiClose.Validaciones;

/// <summary>
/// Valida la longitud de un texto después de quitar espacios al inicio/final
/// y colapsar espacios internos múltiples en uno solo.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class LongitudNormalizadaAttribute : ValidationAttribute
{
    public int Minimo { get; }
    public int Maximo { get; }

    public LongitudNormalizadaAttribute(int minimo, int maximo)
    {
        Minimo = minimo;
        Maximo = maximo;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Null o vacío lo maneja [Required]
        if (value is not string texto)
            return ValidationResult.Success;

        var normalizado = Regex.Replace(texto.Trim(), @"\s+", " ");

        if (normalizado.Length < Minimo || normalizado.Length > Maximo)
        {
            var mensaje = ErrorMessage
                          ?? $"{validationContext.DisplayName} debe tener entre {Minimo} y {Maximo} caracteres (sin contar espacios sobrantes).";

            return new ValidationResult(mensaje, new[] { validationContext.MemberName! });
        }

        return ValidationResult.Success;
    }
}