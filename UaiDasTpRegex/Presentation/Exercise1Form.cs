using UaiDasTpRegex.Core.Constants;
using UaiDasTpRegex.Core.Factories;
using UaiDasTpRegex.Core.Interfaces;
using UaiDasTpRegex.Core.Services;

namespace UaiDasTpRegex.Presentation;

public partial class Exercise1Form : Form
{
    private readonly IValidationService _validationService;
    private readonly IValidatorFactory _validatorFactory;
    private readonly List<(TextBox TextBox, Label Label, IValidator Validator)> _validationControls = [];

    public Exercise1Form(IValidationService validationService, IValidatorFactory validatorFactory)
    {
        _validationService = validationService;
        _validatorFactory = validatorFactory;
        InitializeComponent();
        InitializeValidators();
    }

    private void InitializeValidators()
    {
        var validators = _validatorFactory.CreateExercise1Validators();

        validators
            .Select((validator, index) => (Validator: validator, YPosition: LayoutConstants.Exercise1InitialY + (index * LayoutConstants.Exercise1Spacing)))
            .ToList()
            .ForEach(item => CreateValidationRow(item.Validator, item.YPosition));
    }

    private void CreateValidationRow(IValidator validator, int yPosition)
    {
        var label = new Label
        {
            Text = validator.GetDescription(),
            Location = new Point(LayoutConstants.Exercise1LabelX, yPosition),
            AutoSize = true
        };

        var textBox = new TextBox
        {
            Location = new Point(LayoutConstants.Exercise1TextBoxX, yPosition),
            Width = LayoutConstants.Exercise1TextBoxWidth,
            Name = $"txt{validator.GetType().Name}"
        };

        var resultLabel = new Label
        {
            Location = new Point(LayoutConstants.Exercise1ResultLabelX, yPosition),
            Width = LayoutConstants.Exercise1ResultLabelWidth,
            Text = ValidationMessages.Empty
        };

        textBox.TextChanged += (s, e) => OnTextBoxChanged(textBox, resultLabel, validator);

        Controls.AddRange([label, textBox, resultLabel]);
        _validationControls.Add((textBox, resultLabel, validator));
    }

    private void OnTextBoxChanged(TextBox textBox, Label resultLabel, IValidator validator)
    {
        if (string.IsNullOrEmpty(textBox.Text))
        {
            resultLabel.Text = ValidationMessages.Empty;
            resultLabel.ForeColor = Color.Black;
        }
        else
        {
            var result = _validationService.ValidateInput(validator, textBox.Text);
            resultLabel.Text = result.Message;
            resultLabel.ForeColor = result.IsValid ? Color.Green : Color.Red;
        }
    }
}
