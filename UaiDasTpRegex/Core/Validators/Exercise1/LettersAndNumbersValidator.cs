using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Core.Validators.Exercise1;

public sealed class LettersAndNumbersValidator() 
    : BaseValidator(Exercise1Patterns.LettersAndNumbers, Exercise1Descriptions.LettersAndNumbers);
