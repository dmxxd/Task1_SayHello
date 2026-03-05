using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task1_SayHello
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnTom;
        private Button btnBob;
        private Button btnAlice;
        private Label label1;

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
            this.btnTom = new Button();
            this.btnBob = new Button();
            this.btnAlice = new Button();
            this.label1 = new Label();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            this.label1.Location = new Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(239, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Приветствие по имени";

            this.btnTom.Location = new Point(15, 50);
            this.btnTom.Name = "btnTom";
            this.btnTom.Size = new Size(100, 40);
            this.btnTom.TabIndex = 1;
            this.btnTom.Text = "Tom";
            this.btnTom.UseVisualStyleBackColor = true;
            this.btnTom.Click += new EventHandler(this.btnTom_Click);

            this.btnBob.Location = new Point(130, 50);
            this.btnBob.Name = "btnBob";
            this.btnBob.Size = new Size(100, 40);
            this.btnBob.TabIndex = 2;
            this.btnBob.Text = "Bob";
            this.btnBob.UseVisualStyleBackColor = true;
            this.btnBob.Click += new EventHandler(this.btnBob_Click);

            this.btnAlice.Location = new Point(245, 50);
            this.btnAlice.Name = "btnAlice";
            this.btnAlice.Size = new Size(100, 40);
            this.btnAlice.TabIndex = 3;
            this.btnAlice.Text = "Alice";
            this.btnAlice.UseVisualStyleBackColor = true;
            this.btnAlice.Click += new EventHandler(this.btnAlice_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(364, 121);
            this.Controls.Add(this.btnAlice);
            this.Controls.Add(this.btnBob);
            this.Controls.Add(this.btnTom);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Приветствие по имени";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}