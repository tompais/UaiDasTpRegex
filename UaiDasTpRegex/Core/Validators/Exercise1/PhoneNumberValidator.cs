using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class PhoneNumberValidator() 
    : BaseValidator(Exercise1Patterns.PhoneNumber, Exercise1Descriptions.PhoneNumber);
