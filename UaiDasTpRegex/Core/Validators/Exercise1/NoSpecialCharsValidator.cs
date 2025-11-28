using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class NoSpecialCharsValidator() 
    : BaseValidator(Exercise1Patterns.NoSpecialChars, Exercise1Descriptions.NoSpecialChars);
