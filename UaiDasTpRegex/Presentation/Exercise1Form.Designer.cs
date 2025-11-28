using UaiDasTpRegex.Core.Constants;

namespace UaiDasTpRegex.Presentation
{
    partial class Exercise1Form
    {
        private System.ComponentModel.IContainer? components = null;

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
            SuspendLayout();
            
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 750);
            Text = FormTitles.Exercise1;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScroll = true;
            
            ResumeLayout(false);
        }
    }
}
