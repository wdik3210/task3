namespace helloname1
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

        private void InitializeComponent()
        {
            this.outputBox = new System.Windows.Forms.RichTextBox();
            this.btnTom = new System.Windows.Forms.Button();
            this.btnBob = new System.Windows.Forms.Button();
            this.btnAlice = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // outputBox
            // 
            this.outputBox.Location = new System.Drawing.Point(16, 15);
            this.outputBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.outputBox.Name = "outputBox";
            this.outputBox.ReadOnly = true;
            this.outputBox.Size = new System.Drawing.Size(557, 184);
            this.outputBox.TabIndex = 0;
            this.outputBox.Text = "";
            // 
            // btnTom
            // 
            this.btnTom.Location = new System.Drawing.Point(16, 209);
            this.btnTom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTom.Name = "btnTom";
            this.btnTom.Size = new System.Drawing.Size(172, 37);
            this.btnTom.TabIndex = 1;
            this.btnTom.Text = "Приветствовать Тома";
            this.btnTom.UseVisualStyleBackColor = true;
            this.btnTom.Click += new System.EventHandler(this.btnTom_Click);
            // 
            // btnBob
            // 
            this.btnBob.Location = new System.Drawing.Point(196, 209);
            this.btnBob.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBob.Name = "btnBob";
            this.btnBob.Size = new System.Drawing.Size(172, 37);
            this.btnBob.TabIndex = 2;
            this.btnBob.Text = "Приветствовать Боба";
            this.btnBob.UseVisualStyleBackColor = true;
            this.btnBob.Click += new System.EventHandler(this.btnBob_Click);
            // 
            // btnAlice
            // 
            this.btnAlice.Location = new System.Drawing.Point(376, 209);
            this.btnAlice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAlice.Name = "btnAlice";
            this.btnAlice.Size = new System.Drawing.Size(197, 37);
            this.btnAlice.TabIndex = 3;
            this.btnAlice.Text = "Приветствовать Алису";
            this.btnAlice.UseVisualStyleBackColor = true;
            this.btnAlice.Click += new System.EventHandler(this.btnAlice_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(586, 261);
            this.Controls.Add(this.btnAlice);
            this.Controls.Add(this.btnBob);
            this.Controls.Add(this.btnTom);
            this.Controls.Add(this.outputBox);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Say Hello App";
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.RichTextBox outputBox;
        private System.Windows.Forms.Button btnTom;
        private System.Windows.Forms.Button btnBob;
        private System.Windows.Forms.Button btnAlice;
    }
}