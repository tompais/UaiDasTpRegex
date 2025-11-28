using Microsoft.Extensions.DependencyInjection;
using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Presentation;

public partial class MainForm : Form
{
    private readonly IServiceProvider _serviceProvider;

    public MainForm(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
    }

    private void BtnExercise1_Click(object? sender, EventArgs e)
    {
        var exercise1Form = _serviceProvider.GetRequiredService<Exercise1Form>();
        exercise1Form.ShowDialog();
    }

    private void BtnExercise2_Click(object? sender, EventArgs e)
    {
        var exercise2Form = _serviceProvider.GetRequiredService<Exercise2Form>();
        exercise2Form.ShowDialog();
    }

    private void BtnExercise3_Click(object? sender, EventArgs e)
    {
        var exercise3Form = _serviceProvider.GetRequiredService<Exercise3Form>();
        exercise3Form.ShowDialog();
    }

    private void BtnExercise4_Click(object? sender, EventArgs e)
    {
        var exercise4Form = _serviceProvider.GetRequiredService<Exercise4Form>();
        exercise4Form.ShowDialog();
    }
}
