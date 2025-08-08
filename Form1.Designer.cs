namespace rchapta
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
            this.login = new System.Windows.Forms.Button();
            this.chapta = new System.Windows.Forms.Label();
            this.chaptatxt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // login
            // 
            this.login.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.login.Location = new System.Drawing.Point(243, 307);
            this.login.Name = "login";
            this.login.Size = new System.Drawing.Size(172, 111);
            this.login.TabIndex = 0;
            this.login.Text = "login";
            this.login.UseVisualStyleBackColor = true;
            this.login.Click += new System.EventHandler(this.login_Click);
            // 
            // chapta
            // 
            this.chapta.AutoSize = true;
            this.chapta.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chapta.Location = new System.Drawing.Point(371, 189);
            this.chapta.Name = "chapta";
            this.chapta.Size = new System.Drawing.Size(59, 31);
            this.chapta.TabIndex = 1;
            this.chapta.Text = "000";
            // 
            // chaptatxt
            // 
            this.chaptatxt.Location = new System.Drawing.Point(324, 223);
            this.chaptatxt.Multiline = true;
            this.chaptatxt.Name = "chaptatxt";
            this.chaptatxt.Size = new System.Drawing.Size(175, 78);
            this.chaptatxt.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chaptatxt);
            this.Controls.Add(this.chapta);
            this.Controls.Add(this.login);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button login;
        private System.Windows.Forms.Label chapta;
        private System.Windows.Forms.TextBox chaptatxt;
    }
}

