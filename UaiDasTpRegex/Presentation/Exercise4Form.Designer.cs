using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Presentation
{
    partial class Exercise4Form
    {
        private System.ComponentModel.IContainer? components = null;
        private Label lblInputText = null!;
        private Label lblSearchWord = null!;
        private Label lblReplaceWord = null!;
        private Label lblResultText = null!;
        private TextBox txtInputText = null!;
        private TextBox txtSearchWord = null!;
        private TextBox txtReplaceWord = null!;
        private TextBox txtResultText = null!;
        private CheckBox chkCaseSensitive = null!;
        private CheckBox chkWholeWord = null!;
        private Button btnSearch = null!;
        private Button btnReplaceAll = null!;
        private Button btnClear = null!;
        private GroupBox grpOptions = null!;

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
            lblInputText = new Label();
            lblSearchWord = new Label();
            lblReplaceWord = new Label();
            lblResultText = new Label();
            txtInputText = new TextBox();
            txtSearchWord = new TextBox();
            txtReplaceWord = new TextBox();
            txtResultText = new TextBox();
            chkCaseSensitive = new CheckBox();
            chkWholeWord = new CheckBox();
            btnSearch = new Button();
            btnReplaceAll = new Button();
            btnClear = new Button();
            grpOptions = new GroupBox();
            
            grpOptions.SuspendLayout();
            SuspendLayout();
            
            // lblInputText
            lblInputText.AutoSize = true;
            lblInputText.Location = new Point(20, 20);
            lblInputText.Name = "lblInputText";
            lblInputText.Text = Exercise4Labels.InputText;
            
            // txtInputText
            txtInputText.Location = new Point(20, 45);
            txtInputText.Multiline = true;
            txtInputText.Name = "txtInputText";
            txtInputText.ScrollBars = ScrollBars.Vertical;
            txtInputText.Size = new Size(740, 120);
            
            // lblSearchWord
            lblSearchWord.AutoSize = true;
            lblSearchWord.Location = new Point(20, 180);
            lblSearchWord.Name = "lblSearchWord";
            lblSearchWord.Text = Exercise4Labels.SearchWord;
            
            // txtSearchWord
            txtSearchWord.Location = new Point(20, 205);
            txtSearchWord.Name = "txtSearchWord";
            txtSearchWord.Size = new Size(300, 23);
            
            // lblReplaceWord
            lblReplaceWord.AutoSize = true;
            lblReplaceWord.Location = new Point(340, 180);
            lblReplaceWord.Name = "lblReplaceWord";
            lblReplaceWord.Text = Exercise4Labels.ReplaceWord;
            
            // txtReplaceWord
            txtReplaceWord.Location = new Point(340, 205);
            txtReplaceWord.Name = "txtReplaceWord";
            txtReplaceWord.Size = new Size(300, 23);
            
            // grpOptions
            grpOptions.Controls.Add(chkCaseSensitive);
            grpOptions.Controls.Add(chkWholeWord);
            grpOptions.Location = new Point(20, 245);
            grpOptions.Name = "grpOptions";
            grpOptions.Size = new Size(300, 80);
            grpOptions.TabIndex = 0;
            grpOptions.TabStop = false;
            grpOptions.Text = "Opciones";
            
            // chkCaseSensitive
            chkCaseSensitive.AutoSize = true;
            chkCaseSensitive.Location = new Point(15, 25);
            chkCaseSensitive.Name = "chkCaseSensitive";
            chkCaseSensitive.Text = Exercise4Labels.CaseSensitive;
            
            // chkWholeWord
            chkWholeWord.AutoSize = true;
            chkWholeWord.Location = new Point(15, 50);
            chkWholeWord.Name = "chkWholeWord";
            chkWholeWord.Text = Exercise4Labels.WholeWord;
            
            // btnSearch
            btnSearch.Location = new Point(340, 255);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(140, 30);
            btnSearch.Text = Exercise4Labels.ButtonSearch;
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += OnSearchClick;
            
            // btnReplaceAll
            btnReplaceAll.Location = new Point(340, 295);
            btnReplaceAll.Name = "btnReplaceAll";
            btnReplaceAll.Size = new Size(140, 30);
            btnReplaceAll.Text = Exercise4Labels.ButtonReplaceAll;
            btnReplaceAll.UseVisualStyleBackColor = true;
            btnReplaceAll.Click += OnReplaceAllClick;
            
            // btnClear
            btnClear.Location = new Point(500, 255);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 30);
            btnClear.Text = Exercise4Labels.ButtonClear;
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += OnClearClick;
            
            // lblResultText
            lblResultText.AutoSize = true;
            lblResultText.Location = new Point(20, 345);
            lblResultText.Name = "lblResultText";
            lblResultText.Text = Exercise4Labels.ResultText;
            
            // txtResultText
            txtResultText.BackColor = SystemColors.Control;
            txtResultText.Location = new Point(20, 370);
            txtResultText.Multiline = true;
            txtResultText.Name = "txtResultText";
            txtResultText.ReadOnly = true;
            txtResultText.ScrollBars = ScrollBars.Vertical;
            txtResultText.Size = new Size(740, 120);
            
            // Exercise4Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 511);
            Controls.Add(lblInputText);
            Controls.Add(txtInputText);
            Controls.Add(lblSearchWord);
            Controls.Add(txtSearchWord);
            Controls.Add(lblReplaceWord);
            Controls.Add(txtReplaceWord);
            Controls.Add(grpOptions);
            Controls.Add(btnSearch);
            Controls.Add(btnReplaceAll);
            Controls.Add(btnClear);
            Controls.Add(lblResultText);
            Controls.Add(txtResultText);
            Name = "Exercise4Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = FormTitles.Exercise4;
            
            grpOptions.ResumeLayout(false);
            grpOptions.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
