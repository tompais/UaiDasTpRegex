using UaiDasTpRegex.Core.Constants;
using UaiDasTpRegex.Core.Interfaces;

namespace UaiDasTpRegex.Core.Services;

public interface IValidationService
{
    ValidationResult ValidateInput(IValidator validator, string input);
}

public sealed class ValidationService : IValidationService
{
    public ValidationResult ValidateInput(IValidator validator, string input)
    {
        var isValid = validator.Validate(input);
        var message = isValid ? ValidationMessages.Valid : ValidationMessages.Invalid;
        var result = new ValidationResult(isValid, message);

        return result;
    }
}

public record ValidationResult(bool IsValid, string Message);
