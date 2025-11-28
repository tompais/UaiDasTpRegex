using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class OnlyVowelsValidator() 
    : BaseValidator(Exercise1Patterns.OnlyVowels, Exercise1Descriptions.OnlyVowels);
