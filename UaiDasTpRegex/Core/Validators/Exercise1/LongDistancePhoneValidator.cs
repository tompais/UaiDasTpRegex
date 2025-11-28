using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class LongDistancePhoneValidator() 
    : BaseValidator(Exercise1Patterns.LongDistancePhone, Exercise1Descriptions.LongDistancePhone);
