using UaiDasTpRegex.Core.Constants;
using UaiDasTpRegex.Core.Factories;
using UaiDasTpRegex.Core.Models;
using UaiDasTpRegex.Core.Services;

namespace UaiDasTpRegex.Presentation;

public partial class Exercise2Form : Form
{
    private readonly IPatternMatcherService _patternMatcherService;
    private readonly IValidatorFactory _validatorFactory;
    private readonly List<RegexPattern> _patterns;

    public Exercise2Form(IPatternMatcherService patternMatcherService, IValidatorFactory validatorFactory)
    {
        _patternMatcherService = patternMatcherService;
        _validatorFactory = validatorFactory;
        InitializeComponent();

        _patterns = [.. _validatorFactory.CreateExercise2Patterns()];
        InitializeControls();
    }

    private void InitializeControls()
    {
        cboPatterns.DataSource = _patterns;
        cboPatterns.DisplayMember = nameof(RegexPattern.Name);
        cboPatterns.SelectedIndexChanged += OnPatternChanged;

        txtInput.TextChanged += OnInputChanged;

        if (_patterns.Any())
        {
            cboPatterns.SelectedIndex = 0;
        }
    }

    private void OnPatternChanged(object? sender, EventArgs e)
    {
        if (cboPatterns.SelectedItem is RegexPattern pattern)
        {
            txtPattern.Text = pattern.Pattern;
            ProcessMatches();
        }
    }

    private void OnInputChanged(object? sender, EventArgs e) => ProcessMatches();

    private void ProcessMatches()
    {
        if (cboPatterns.SelectedItem is RegexPattern pattern)
        {
            var result = _patternMatcherService.FindMatches(pattern.Pattern, txtInput.Text);
            DisplayResults(result);
        }
        else
        {
            txtResults.Clear();
        }
    }

    private void DisplayResults(MatchResult result)
    {
        if (result.Count == 0)
        {
            txtResults.Text = Exercise2Labels.NoMatches;
        }
        else
        {
            var resultLines = result.Matches
                .Select((match, index) => $"{index + 1}. {match}");

            var resultText = $"{result.Count} {Exercise2Labels.MatchCount}{Environment.NewLine}{Environment.NewLine}";
            resultText += string.Join(Environment.NewLine, resultLines);

            txtResults.Text = resultText;
        }
    }
}
