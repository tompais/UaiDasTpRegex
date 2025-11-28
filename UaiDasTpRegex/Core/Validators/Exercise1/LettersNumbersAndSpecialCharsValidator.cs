using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class LettersNumbersAndSpecialCharsValidator() 
    : BaseValidator(Exercise1Patterns.LettersNumbersAndSpecialChars, Exercise1Descriptions.LettersNumbersAndSpecialChars);
