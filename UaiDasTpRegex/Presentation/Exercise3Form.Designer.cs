using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Presentation
{
    partial class Exercise3Form
    {
        private System.ComponentModel.IContainer? components = null;
        private GroupBox grpNameAndLastName = null!;
        private GroupBox grpShoppingList = null!;
        private Label lblExpression = null!;
        private Label lblNameInput = null!;
        private Label lblNameFormat = null!;
        private Label lblShoppingInput = null!;
        private Label lblShoppingFormat = null!;
        private Label lblOnePerLine = null!;
        private Label lblGridTitle = null!;
        private TextBox txtExpression = null!;
        private TextBox txtNameInput = null!;
        private TextBox txtShoppingInput = null!;
        private Button btnEvaluate = null!;
        private Button btnLoadShoppingList = null!;
        private DataGridView grdShoppingList = null!;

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
            grpNameAndLastName = new GroupBox();
            grpShoppingList = new GroupBox();
            lblExpression = new Label();
            lblNameInput = new Label();
            lblNameFormat = new Label();
            lblShoppingInput = new Label();
            lblShoppingFormat = new Label();
            lblOnePerLine = new Label();
            lblGridTitle = new Label();
            txtExpression = new TextBox();
            txtNameInput = new TextBox();
            txtShoppingInput = new TextBox();
            btnEvaluate = new Button();
            btnLoadShoppingList = new Button();
            grdShoppingList = new DataGridView();
            
            grpNameAndLastName.SuspendLayout();
            grpShoppingList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdShoppingList).BeginInit();
            SuspendLayout();
            
            // grpNameAndLastName
            grpNameAndLastName.Controls.Add(lblExpression);
            grpNameAndLastName.Controls.Add(txtExpression);
            grpNameAndLastName.Controls.Add(lblNameInput);
            grpNameAndLastName.Controls.Add(lblNameFormat);
            grpNameAndLastName.Controls.Add(txtNameInput);
            grpNameAndLastName.Controls.Add(btnEvaluate);
            grpNameAndLastName.Location = new Point(12, 12);
            grpNameAndLastName.Name = "grpNameAndLastName";
            grpNameAndLastName.Size = new Size(760, 120);
            grpNameAndLastName.TabIndex = 0;
            grpNameAndLastName.TabStop = false;
            grpNameAndLastName.Text = Exercise3Labels.GroupBoxNameAndLastName;
            
            // lblExpression
            lblExpression.AutoSize = true;
            lblExpression.Location = new Point(10, 25);
            lblExpression.Name = "lblExpression";
            lblExpression.Text = Exercise3Labels.ValidationExpression;
            
            // txtExpression
            txtExpression.Location = new Point(165, 22);
            txtExpression.Name = "txtExpression";
            txtExpression.Size = new Size(580, 23);
            txtExpression.ReadOnly = true;
            txtExpression.BackColor = SystemColors.Control;
            txtExpression.Font = new Font("Consolas", 9F);
            
            // lblNameInput
            lblNameInput.AutoSize = true;
            lblNameInput.Location = new Point(10, 55);
            lblNameInput.Name = "lblNameInput";
            lblNameInput.Text = Exercise3Labels.EnterNameAndLastName;
            
            // lblNameFormat
            lblNameFormat.AutoSize = true;
            lblNameFormat.Location = new Point(10, 72);
            lblNameFormat.Name = "lblNameFormat";
            lblNameFormat.Size = new Size(740, 15);
            lblNameFormat.Text = Exercise3Labels.NameFormat;
            
            // txtNameInput
            txtNameInput.Location = new Point(10, 90);
            txtNameInput.Name = "txtNameInput";
            txtNameInput.Size = new Size(350, 23);
            
            // btnEvaluate
            btnEvaluate.Location = new Point(370, 88);
            btnEvaluate.Name = "btnEvaluate";
            btnEvaluate.Size = new Size(100, 27);
            btnEvaluate.Text = Exercise3Labels.ButtonEvaluate;
            btnEvaluate.UseVisualStyleBackColor = true;
            btnEvaluate.Click += OnEvaluateClick;
            
            // grpShoppingList
            grpShoppingList.Controls.Add(lblShoppingInput);
            grpShoppingList.Controls.Add(lblShoppingFormat);
            grpShoppingList.Controls.Add(lblOnePerLine);
            grpShoppingList.Controls.Add(txtShoppingInput);
            grpShoppingList.Controls.Add(btnLoadShoppingList);
            grpShoppingList.Controls.Add(lblGridTitle);
            grpShoppingList.Controls.Add(grdShoppingList);
            grpShoppingList.Location = new Point(12, 145);
            grpShoppingList.Name = "grpShoppingList";
            grpShoppingList.Size = new Size(760, 240);
            grpShoppingList.TabIndex = 1;
            grpShoppingList.TabStop = false;
            grpShoppingList.Text = Exercise3Labels.GroupBoxShoppingList;
            
            // lblShoppingInput
            lblShoppingInput.AutoSize = true;
            lblShoppingInput.Location = new Point(10, 25);
            lblShoppingInput.Name = "lblShoppingInput";
            lblShoppingInput.Text = Exercise3Labels.EnterShoppingList;
            
            // lblShoppingFormat
            lblShoppingFormat.AutoSize = true;
            lblShoppingFormat.Location = new Point(10, 42);
            lblShoppingFormat.Name = "lblShoppingFormat";
            lblShoppingFormat.Text = Exercise3Labels.ShoppingFormat;
            
            // lblOnePerLine
            lblOnePerLine.AutoSize = true;
            lblOnePerLine.Location = new Point(10, 59);
            lblOnePerLine.Name = "lblOnePerLine";
            lblOnePerLine.Text = Exercise3Labels.OneProductPerLine;
            
            // txtShoppingInput
            txtShoppingInput.Location = new Point(10, 80);
            txtShoppingInput.Multiline = true;
            txtShoppingInput.Name = "txtShoppingInput";
            txtShoppingInput.ScrollBars = ScrollBars.Both;
            txtShoppingInput.Size = new Size(280, 145);
            
            // btnLoadShoppingList
            btnLoadShoppingList.Location = new Point(300, 125);
            btnLoadShoppingList.Name = "btnLoadShoppingList";
            btnLoadShoppingList.Size = new Size(110, 30);
            btnLoadShoppingList.Text = Exercise3Labels.ButtonLoad;
            btnLoadShoppingList.UseVisualStyleBackColor = true;
            btnLoadShoppingList.Click += OnLoadShoppingListClick;
            
            // lblGridTitle
            lblGridTitle.AutoSize = true;
            lblGridTitle.Location = new Point(420, 25);
            lblGridTitle.Name = "lblGridTitle";
            lblGridTitle.Text = Exercise3Labels.ShoppingListGrid;
            
            // grdShoppingList
            grdShoppingList.AllowDrop = false;
            grdShoppingList.AllowUserToAddRows = false;
            grdShoppingList.AllowUserToDeleteRows = false;
            grdShoppingList.AllowUserToResizeColumns = false;
            grdShoppingList.AllowUserToResizeRows = false;
            grdShoppingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdShoppingList.Columns.Add("cProduct", Exercise3Labels.ProductColumn);
            grdShoppingList.Columns.Add("cQuantity", Exercise3Labels.QuantityColumn);
            grdShoppingList.Location = new Point(420, 45);
            grdShoppingList.Name = "grdShoppingList";
            grdShoppingList.ReadOnly = true;
            grdShoppingList.RowHeadersVisible = false;
            grdShoppingList.Size = new Size(325, 180);
            
            // Exercise3Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 401);
            Controls.Add(grpNameAndLastName);
            Controls.Add(grpShoppingList);
            Name = "Exercise3Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = FormTitles.Exercise3;
            
            grpNameAndLastName.ResumeLayout(false);
            grpNameAndLastName.PerformLayout();
            grpShoppingList.ResumeLayout(false);
            grpShoppingList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdShoppingList).EndInit();
            ResumeLayout(false);
        }
    }
}
