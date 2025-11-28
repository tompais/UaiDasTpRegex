using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class PostalCodeValidator() 
    : BaseValidator(Exercise1Patterns.PostalCode, Exercise1Descriptions.PostalCode);
