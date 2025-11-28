using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class OnlySpecialCharsValidator() 
    : BaseValidator(Exercise1Patterns.OnlySpecialChars, Exercise1Descriptions.OnlySpecialChars);
