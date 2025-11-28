using UaiDasTpRegex.Core.Constants;
using UaiDasTpRegex.Core.Services;

namespace UaiDasTpRegex.Presentation;

public partial class Exercise4Form : Form
{
    private readonly ISearchReplaceService _searchReplaceService;

    public Exercise4Form(ISearchReplaceService searchReplaceService)
    {
        _searchReplaceService = searchReplaceService;
        InitializeComponent();
    }

    private void OnSearchClick(object? sender, EventArgs e)
    {
        if (!ValidateInputs(requireReplace: false))
        {
            return;
        }

        var result = _searchReplaceService.FindOccurrences(
            txtInputText.Text,
            txtSearchWord.Text,
            chkCaseSensitive.Checked,
            chkWholeWord.Checked
        );

        if (result.Count == 0)
        {
            MessageBox.Show(Exercise4Labels.NoMatches, Exercise4Messages.SuccessTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            var message = $"{result.Count} {Exercise4Labels.MatchesFound}";
            MessageBox.Show(message, Exercise4Messages.SuccessTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void OnReplaceAllClick(object? sender, EventArgs e)
    {
        if (!ValidateInputs(requireReplace: true))
        {
            return;
        }

        var result = _searchReplaceService.ReplaceAll(
            txtInputText.Text,
            txtSearchWord.Text,
            txtReplaceWord.Text,
            chkCaseSensitive.Checked,
            chkWholeWord.Checked
        );

        txtResultText.Text = result.ModifiedText;

        if (result.ReplacementCount > 0)
        {
            var message = string.Format(Exercise4Messages.ReplaceSuccess, result.ReplacementCount);
            MessageBox.Show(message, Exercise4Messages.SuccessTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show(Exercise4Labels.NoMatches, Exercise4Messages.SuccessTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void OnClearClick(object? sender, EventArgs e)
    {
        txtInputText.Clear();
        txtSearchWord.Clear();
        txtReplaceWord.Clear();
        txtResultText.Clear();
        chkCaseSensitive.Checked = false;
        chkWholeWord.Checked = false;
    }

    private bool ValidateInputs(bool requireReplace)
    {
        if (string.IsNullOrWhiteSpace(txtInputText.Text))
        {
            MessageBox.Show(Exercise4Messages.TextRequired, Exercise4Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtSearchWord.Text))
        {
            MessageBox.Show(Exercise4Messages.SearchRequired, Exercise4Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (requireReplace && string.IsNullOrWhiteSpace(txtReplaceWord.Text))
        {
            MessageBox.Show(Exercise4Messages.ReplaceRequired, Exercise4Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }
}
