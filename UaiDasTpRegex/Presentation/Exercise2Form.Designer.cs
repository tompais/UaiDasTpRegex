using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Presentation
{
    partial class Exercise2Form
    {
        private System.ComponentModel.IContainer? components = null;
        private ComboBox cboPatterns = null!;
        private TextBox txtPattern = null!;
        private TextBox txtInput = null!;
        private TextBox txtResults = null!;
        private Label lblPatternSelector = null!;
        private Label lblPatternDisplay = null!;
        private Label lblInputText = null!;
        private Label lblResults = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblPatternSelector = new Label();
            cboPatterns = new ComboBox();
            lblPatternDisplay = new Label();
            txtPattern = new TextBox();
            lblInputText = new Label();
            txtInput = new TextBox();
            lblResults = new Label();
            txtResults = new TextBox();
            SuspendLayout();
            
            // lblPatternSelector
            lblPatternSelector.AutoSize = true;
            lblPatternSelector.Location = new Point(20, 20);
            lblPatternSelector.Name = "lblPatternSelector";
            lblPatternSelector.Size = new Size(120, 15);
            lblPatternSelector.Text = Exercise2Labels.PatternSelector;
            
            // cboPatterns
            cboPatterns.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPatterns.FormattingEnabled = true;
            cboPatterns.Location = new Point(20, 45);
            cboPatterns.Name = "cboPatterns";
            cboPatterns.Size = new Size(740, 23);
            
            // lblPatternDisplay
            lblPatternDisplay.AutoSize = true;
            lblPatternDisplay.Location = new Point(20, 85);
            lblPatternDisplay.Name = "lblPatternDisplay";
            lblPatternDisplay.Size = new Size(120, 15);
            lblPatternDisplay.Text = Exercise2Labels.PatternDisplay;
            
            // txtPattern
            txtPattern.Location = new Point(20, 110);
            txtPattern.Name = "txtPattern";
            txtPattern.ReadOnly = true;
            txtPattern.Size = new Size(740, 23);
            txtPattern.BackColor = SystemColors.Control;
            txtPattern.Font = new Font("Consolas", 9F);
            
            // lblInputText
            lblInputText.AutoSize = true;
            lblInputText.Location = new Point(20, 150);
            lblInputText.Name = "lblInputText";
            lblInputText.Size = new Size(100, 15);
            lblInputText.Text = Exercise2Labels.InputText;
            
            // txtInput
            txtInput.Location = new Point(20, 175);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(740, 80);
            txtInput.ScrollBars = ScrollBars.Vertical;
            
            // lblResults
            lblResults.AutoSize = true;
            lblResults.Location = new Point(20, 270);
            lblResults.Name = "lblResults";
            lblResults.Size = new Size(120, 15);
            lblResults.Text = Exercise2Labels.Results;
            
            // txtResults
            txtResults.Location = new Point(20, 295);
            txtResults.Multiline = true;
            txtResults.Name = "txtResults";
            txtResults.ReadOnly = true;
            txtResults.Size = new Size(740, 200);
            txtResults.ScrollBars = ScrollBars.Vertical;
            txtResults.BackColor = SystemColors.Control;
            txtResults.Font = new Font("Consolas", 9F);
            
            // Exercise2Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 521);
            Controls.Add(lblPatternSelector);
            Controls.Add(cboPatterns);
            Controls.Add(lblPatternDisplay);
            Controls.Add(txtPattern);
            Controls.Add(lblInputText);
            Controls.Add(txtInput);
            Controls.Add(lblResults);
            Controls.Add(txtResults);
            Name = "Exercise2Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = FormTitles.Exercise2;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
