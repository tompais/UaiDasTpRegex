using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class OnlyNumbersValidator() 
    : BaseValidator(Exercise1Patterns.OnlyNumbers, Exercise1Descriptions.OnlyNumbers);
