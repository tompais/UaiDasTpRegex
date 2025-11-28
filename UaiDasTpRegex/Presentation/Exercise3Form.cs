using UaiDasTpRegex.Core.Constants;
using UaiDasTpRegex.Core.Services;

namespace UaiDasTpRegex.Presentation;

public partial class Exercise3Form : Form
{
    private readonly IGroupParserService _groupParserService;

    public Exercise3Form(IGroupParserService groupParserService)
    {
        _groupParserService = groupParserService;
        InitializeComponent();
        InitializeForm();
    }

    private void InitializeForm()
    {
        txtExpression.Text = Exercise3Patterns.NameAndLastName;
    }

    private void OnEvaluateClick(object? sender, EventArgs e)
    {
        var result = _groupParserService.ValidateNameAndLastName(txtExpression.Text, txtNameInput.Text);

        if (result.IsValid)
        {
            var message = string.Format(Exercise3Messages.ValidNameFormat, result.FirstName, result.LastName);
            MessageBox.Show(message, Exercise3Messages.SuccessTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            MessageBox.Show(Exercise3Messages.InvalidNameFormat, Exercise3Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnLoadShoppingListClick(object? sender, EventArgs e)
    {
        grdShoppingList.Rows.Clear();
        
        var items = _groupParserService.ParseShoppingList(Exercise3Patterns.ShoppingList, txtShoppingInput.Text);
        
        items
            .ToList()
            .ForEach(item => grdShoppingList.Rows.Add(item.Product, item.Quantity));
    }
}
