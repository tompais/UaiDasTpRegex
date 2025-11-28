using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class UrlValidator() 
    : BaseValidator(Exercise1Patterns.Url, Exercise1Descriptions.Url);
