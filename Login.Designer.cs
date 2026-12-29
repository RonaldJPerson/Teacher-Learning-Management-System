namespace Assignemt_4._3
{
    partial class Form1Login
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblDemo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.btnLogin.Location = new System.Drawing.Point(60, 110);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(130, 39);
            this.btnLogin.TabIndex = 0;
            this.btnLogin.Text = "Open demo";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnExit.Location = new System.Drawing.Point(210, 110);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(130, 39);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            this.lblDemo.Location = new System.Drawing.Point(30, 25);
            this.lblDemo.Name = "lblDemo";
            this.lblDemo.Size = new System.Drawing.Size(340, 70);
            this.lblDemo.Text = "Demo only — no authentication or data protection. Use fictional student data only.";
            this.lblDemo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ClientSize = new System.Drawing.Size(400, 180);
            this.Controls.Add(this.lblDemo);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student records demo";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblDemo;
    }
}
