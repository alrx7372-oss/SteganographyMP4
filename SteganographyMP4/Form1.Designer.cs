namespace SteganographyMP4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnEncode;
        private System.Windows.Forms.Button btnDecode;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnSelect = new System.Windows.Forms.Button();
            this.btnEncode = new System.Windows.Forms.Button();
            this.btnDecode = new System.Windows.Forms.Button();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.lblFile = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblLength = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();

            this.SuspendLayout();

            // btnSelect
            this.btnSelect.Location = new System.Drawing.Point(20, 20);
            this.btnSelect.Size = new System.Drawing.Size(150, 30);
            this.btnSelect.Text = "Выбрать MP4";
            this.btnSelect.Click += new System.EventHandler(this.BtnSelect_Click);

            // btnEncode
            this.btnEncode.Location = new System.Drawing.Point(20, 280);
            this.btnEncode.Size = new System.Drawing.Size(150, 30);
            this.btnEncode.Text = "Скрыть сообщение";
            this.btnEncode.Click += new System.EventHandler(this.BtnEncode_Click);

            // btnDecode
            this.btnDecode.Location = new System.Drawing.Point(200, 280);
            this.btnDecode.Size = new System.Drawing.Size(150, 30);
            this.btnDecode.Text = "Извлечь сообщение";
            this.btnDecode.Click += new System.EventHandler(this.BtnDecode_Click);

            // txtMessage
            this.txtMessage.Location = new System.Drawing.Point(20, 90);
            this.txtMessage.Multiline = true;
            this.txtMessage.Size = new System.Drawing.Size(330, 150);
            this.txtMessage.TextChanged += new System.EventHandler(this.TxtMessage_TextChanged);

            // lblFile
            this.lblFile.Location = new System.Drawing.Point(20, 60);
            this.lblFile.Size = new System.Drawing.Size(330, 20);
            this.lblFile.Text = "Файл не выбран";

            // lblLength
            this.lblLength.Location = new System.Drawing.Point(20, 250);
            this.lblLength.Size = new System.Drawing.Size(330, 20);

            // lblInfo
            this.lblInfo.Location = new System.Drawing.Point(20, 320);
            this.lblInfo.Size = new System.Drawing.Size(330, 20);

            // progressBar
            this.progressBar.Location = new System.Drawing.Point(20, 350);
            this.progressBar.Size = new System.Drawing.Size(330, 20);
            this.progressBar.Visible = false;

            // Form1
            this.ClientSize = new System.Drawing.Size(380, 400);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnEncode);
            this.Controls.Add(this.btnDecode);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.lblFile);
            this.Controls.Add(this.lblLength);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.progressBar);
            this.Text = "Стеганография MP4";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
