namespace WinFormsApp4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnBasla = new Button();
            lblXal = new Label();
            lblVaxt = new Label();
            lblCizgi = new Label();
            ulduz = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            btnBasla.Location = new Point(10, 12);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(105, 35);
            btnBasla.TabIndex = 0;
            btnBasla.Text = "Başla";
            btnBasla.UseVisualStyleBackColor = true;
            btnBasla.Click += btnBasla_Click;
            lblXal.AutoSize = true;
            lblXal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblXal.Location = new Point(150, 19);
            lblXal.Name = "lblXal";
            lblXal.Size = new Size(54, 21);
            lblXal.TabIndex = 1;
            lblXal.Text = "Xal: 0";
            lblVaxt.AutoSize = true;
            lblVaxt.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblVaxt.Location = new Point(460, 19);
            lblVaxt.Name = "lblVaxt";
            lblVaxt.Size = new Size(75, 21);
            lblVaxt.TabIndex = 2;
            lblVaxt.Text = "Vaxt: 30";
            lblCizgi.BorderStyle = BorderStyle.Fixed3D;
            lblCizgi.Location = new Point(0, 60);
            lblCizgi.Name = "lblCizgi";
            lblCizgi.Size = new Size(600, 2);
            lblCizgi.TabIndex = 3;
            ulduz.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            ulduz.ForeColor = Color.FromArgb(245, 180, 0);
            ulduz.Location = new Point(270, 220);
            ulduz.Name = "ulduz";
            ulduz.Size = new Size(55, 55);
            ulduz.TabIndex = 4;
            ulduz.Text = "★";
            ulduz.UseVisualStyleBackColor = true;
            ulduz.Click += ulduz_Click;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            timer2.Interval = 800;
            timer2.Tick += timer2_Tick;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 450);
            Controls.Add(ulduz);
            Controls.Add(lblCizgi);
            Controls.Add(lblVaxt);
            Controls.Add(lblXal);
            Controls.Add(btnBasla);
            Name = "Form1";
            Text = "Ulduz toplama";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBasla;
        private Label lblXal;
        private Label lblVaxt;
        private Label lblCizgi;
        private Button ulduz;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
    }
}