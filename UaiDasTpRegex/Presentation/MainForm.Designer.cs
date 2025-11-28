using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Presentation
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Button btnExercise1 = null!;
        private Button btnExercise2 = null!;
        private Button btnExercise3 = null!;
        private Button btnExercise4 = null!;
        private Label lblTitle = null!;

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
            lblTitle = new Label();
            btnExercise1 = new Button();
            btnExercise2 = new Button();
            btnExercise3 = new Button();
            btnExercise4 = new Button();
            SuspendLayout();
            
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(180, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(440, 30);
            lblTitle.Text = FormTitles.MainFormHeader;
            
            btnExercise1.Location = new Point(250, 100);
            btnExercise1.Name = "btnExercise1";
            btnExercise1.Size = new Size(300, 50);
            btnExercise1.Text = FormTitles.Exercise1Button;
            btnExercise1.UseVisualStyleBackColor = true;
            btnExercise1.Click += BtnExercise1_Click;
            
            btnExercise2.Location = new Point(250, 170);
            btnExercise2.Name = "btnExercise2";
            btnExercise2.Size = new Size(300, 50);
            btnExercise2.Text = FormTitles.Exercise2Button;
            btnExercise2.UseVisualStyleBackColor = true;
            btnExercise2.Click += BtnExercise2_Click;
            
            btnExercise3.Location = new Point(250, 240);
            btnExercise3.Name = "btnExercise3";
            btnExercise3.Size = new Size(300, 50);
            btnExercise3.Text = FormTitles.Exercise3Button;
            btnExercise3.UseVisualStyleBackColor = true;
            btnExercise3.Click += BtnExercise3_Click;
            
            btnExercise4.Location = new Point(250, 310);
            btnExercise4.Name = "btnExercise4";
            btnExercise4.Size = new Size(300, 50);
            btnExercise4.Text = FormTitles.Exercise4Button;
            btnExercise4.UseVisualStyleBackColor = true;
            btnExercise4.Click += BtnExercise4_Click;
            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTitle);
            Controls.Add(btnExercise1);
            Controls.Add(btnExercise2);
            Controls.Add(btnExercise3);
            Controls.Add(btnExercise4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = FormTitles.MainForm;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
