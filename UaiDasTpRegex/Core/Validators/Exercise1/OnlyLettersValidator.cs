using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class OnlyLettersValidator() 
    : BaseValidator(Exercise1Patterns.OnlyLetters, Exercise1Descriptions.OnlyLetters);
