using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class EmailValidator() 
    : BaseValidator(Exercise1Patterns.Email, Exercise1Descriptions.Email);
