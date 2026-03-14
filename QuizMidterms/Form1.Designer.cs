namespace QuizMidterms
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
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.lbl1 = new System.Windows.Forms.Label();
            this.btnClassmates = new System.Windows.Forms.Button();
            this.btnLetters = new System.Windows.Forms.Button();
            this.btnMessage = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtMessage
            // 
            this.txtMessage.Location = new System.Drawing.Point(39, 103);
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(289, 58);
            this.txtMessage.TabIndex = 0;
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.Location = new System.Drawing.Point(35, 81);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(107, 19);
            this.lbl1.TabIndex = 1;
            this.lbl1.Text = "Enter a message";
            // 
            // btnClassmates
            // 
            this.btnClassmates.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClassmates.Location = new System.Drawing.Point(39, 226);
            this.btnClassmates.Name = "btnClassmates";
            this.btnClassmates.Size = new System.Drawing.Size(162, 40);
            this.btnClassmates.TabIndex = 2;
            this.btnClassmates.Text = "Show Classmates";
            this.btnClassmates.UseVisualStyleBackColor = true;
            this.btnClassmates.Click += new System.EventHandler(this.btnClassmates_Click);
            // 
            // btnLetters
            // 
            this.btnLetters.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLetters.Location = new System.Drawing.Point(39, 272);
            this.btnLetters.Name = "btnLetters";
            this.btnLetters.Size = new System.Drawing.Size(162, 40);
            this.btnLetters.TabIndex = 3;
            this.btnLetters.Text = "2D Array";
            this.btnLetters.UseVisualStyleBackColor = true;
            this.btnLetters.Click += new System.EventHandler(this.btnLetters_Click);
            // 
            // btnMessage
            // 
            this.btnMessage.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMessage.Location = new System.Drawing.Point(39, 180);
            this.btnMessage.Name = "btnMessage";
            this.btnMessage.Size = new System.Drawing.Size(162, 40);
            this.btnMessage.TabIndex = 4;
            this.btnMessage.Text = "Enter Message";
            this.btnMessage.UseVisualStyleBackColor = true;
            this.btnMessage.Click += new System.EventHandler(this.btnMessage_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnMessage);
            this.Controls.Add(this.btnLetters);
            this.Controls.Add(this.btnClassmates);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.txtMessage);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Button btnClassmates;
        private System.Windows.Forms.Button btnLetters;
        private System.Windows.Forms.Button btnMessage;
    }
}

