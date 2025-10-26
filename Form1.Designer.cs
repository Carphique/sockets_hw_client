namespace sockets_hw_client
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtFileContent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtFilePath = new TextBox();
            btnSend = new Button();
            txtFileContent = new TextBox();
            SuspendLayout();
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(12, 12);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.PlaceholderText = "Введіть шлях до файлу";
            txtFilePath.Size = new Size(400, 31);
            txtFilePath.TabIndex = 0;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(420, 12);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(108, 31);
            btnSend.TabIndex = 1;
            btnSend.Text = "Отримати файл";
            btnSend.Click += btnSend_Click;
            // 
            // txtFileContent
            // 
            txtFileContent.Location = new Point(12, 50);
            txtFileContent.Multiline = true;
            txtFileContent.Name = "txtFileContent";
            txtFileContent.ScrollBars = ScrollBars.Both;
            txtFileContent.Size = new Size(508, 300);
            txtFileContent.TabIndex = 2;
            // 
            // Form1
            // 
            ClientSize = new Size(540, 370);
            Controls.Add(txtFilePath);
            Controls.Add(btnSend);
            Controls.Add(txtFileContent);
            Name = "Form1";
            Text = "TCP Клієнт - Отримання файлу";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
