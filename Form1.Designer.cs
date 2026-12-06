using System.Drawing;
using System.Windows.Forms;

namespace frmboottosafemode
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox1 = new GroupBox();
            lbltitle = new Label();
            groupBox2 = new GroupBox();
            btnboot = new Button();
            groupBox3 = new GroupBox();
            lblinfo = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lbltitle);
            groupBox1.Location = new Point(1, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(360, 70);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // lbltitle
            // 
            lbltitle.AutoSize = true;
            lbltitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lbltitle.ForeColor = Color.Blue;
            lbltitle.Location = new Point(21, 19);
            lbltitle.Name = "lbltitle";
            lbltitle.Size = new Size(318, 32);
            lbltitle.TabIndex = 0;
            lbltitle.Text = "BOOT TO SAFEMODE TOOL";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnboot);
            groupBox2.Location = new Point(1, 76);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(360, 70);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // btnboot
            // 
            btnboot.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnboot.Location = new Point(81, 19);
            btnboot.Name = "btnboot";
            btnboot.Size = new Size(190, 45);
            btnboot.TabIndex = 0;
            btnboot.Text = "BOOT";
            btnboot.UseVisualStyleBackColor = true;
            btnboot.Click += btnboot_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblinfo);
            groupBox3.Location = new Point(1, 152);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(360, 53);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            // 
            // lblinfo
            // 
            lblinfo.AutoSize = true;
            lblinfo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblinfo.Location = new Point(50, 31);
            lblinfo.Name = "lblinfo";
            lblinfo.Size = new Size(45, 17);
            lblinfo.TabIndex = 0;
            lblinfo.Text = "label1";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(362, 209);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(378, 248);
            MinimizeBox = false;
            MinimumSize = new Size(378, 248);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label lbltitle;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button btnboot;
        private Label lblinfo;
        private System.Windows.Forms.Timer timer1;
    }
}
