namespace baby
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.spawnbtn = new System.Windows.Forms.Button();
            this.namebox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // spawnbtn
            // 
            this.spawnbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.spawnbtn.Location = new System.Drawing.Point(334, 193);
            this.spawnbtn.Name = "spawnbtn";
            this.spawnbtn.Size = new System.Drawing.Size(197, 131);
            this.spawnbtn.TabIndex = 0;
            this.spawnbtn.Text = "Spawn";
            this.spawnbtn.UseVisualStyleBackColor = true;
            this.spawnbtn.Click += new System.EventHandler(this.spawnbtn_Click);
            // 
            // namebox
            // 
            this.namebox.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.namebox.Location = new System.Drawing.Point(334, 141);
            this.namebox.Name = "namebox";
            this.namebox.Size = new System.Drawing.Size(184, 32);
            this.namebox.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.namebox);
            this.Controls.Add(this.spawnbtn);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button spawnbtn;
        private System.Windows.Forms.TextBox namebox;
    }
}

