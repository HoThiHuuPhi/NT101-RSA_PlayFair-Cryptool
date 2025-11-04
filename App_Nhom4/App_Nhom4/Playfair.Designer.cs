namespace App_Nhom4
{
    partial class Playfair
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
            this.label4 = new System.Windows.Forms.Label();
            this.btn_read = new System.Windows.Forms.Button();
            this.btn_write = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.rtb_output = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_key = new System.Windows.Forms.TextBox();
            this.btn_enc = new System.Windows.Forms.Button();
            this.btn_dec = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.rtb_input = new System.Windows.Forms.RichTextBox();
            this.txt_keybox = new System.Windows.Forms.RichTextBox();
            this.btn_clear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.ForeColor = System.Drawing.Color.DarkRed;
            this.label4.Location = new System.Drawing.Point(242, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(315, 36);
            this.label4.TabIndex = 24;
            this.label4.Text = "Playfair Cipher Utility";
            // 
            // btn_read
            // 
            this.btn_read.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_read.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_read.ForeColor = System.Drawing.Color.IndianRed;
            this.btn_read.Location = new System.Drawing.Point(62, 245);
            this.btn_read.Name = "btn_read";
            this.btn_read.Size = new System.Drawing.Size(109, 33);
            this.btn_read.TabIndex = 23;
            this.btn_read.Text = "Import from file";
            this.btn_read.UseVisualStyleBackColor = false;
            this.btn_read.Click += new System.EventHandler(this.btn_read_Click);
            // 
            // btn_write
            // 
            this.btn_write.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_write.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_write.ForeColor = System.Drawing.Color.IndianRed;
            this.btn_write.Location = new System.Drawing.Point(62, 443);
            this.btn_write.Name = "btn_write";
            this.btn_write.Size = new System.Drawing.Size(110, 30);
            this.btn_write.TabIndex = 22;
            this.btn_write.Text = "Import from file";
            this.btn_write.UseVisualStyleBackColor = false;
            this.btn_write.Click += new System.EventHandler(this.btn_write_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label3.Location = new System.Drawing.Point(59, 286);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 20);
            this.label3.TabIndex = 20;
            this.label3.Text = "Import from file";
            // 
            // rtb_output
            // 
            this.rtb_output.Location = new System.Drawing.Point(63, 309);
            this.rtb_output.Name = "rtb_output";
            this.rtb_output.ReadOnly = true;
            this.rtb_output.Size = new System.Drawing.Size(387, 128);
            this.rtb_output.TabIndex = 19;
            this.rtb_output.Text = "";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label2.Location = new System.Drawing.Point(517, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 20);
            this.label2.TabIndex = 18;
            this.label2.Text = "Enter key:";
            // 
            // txt_key
            // 
            this.txt_key.Location = new System.Drawing.Point(521, 103);
            this.txt_key.Name = "txt_key";
            this.txt_key.Size = new System.Drawing.Size(228, 22);
            this.txt_key.TabIndex = 17;
            this.txt_key.TextChanged += new System.EventHandler(this.txt_key_TextChanged_1);
            // 
            // btn_enc
            // 
            this.btn_enc.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_enc.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_enc.ForeColor = System.Drawing.Color.IndianRed;
            this.btn_enc.Location = new System.Drawing.Point(603, 309);
            this.btn_enc.Name = "btn_enc";
            this.btn_enc.Size = new System.Drawing.Size(106, 53);
            this.btn_enc.TabIndex = 16;
            this.btn_enc.Text = "Encrypt";
            this.btn_enc.UseVisualStyleBackColor = false;
            this.btn_enc.Click += new System.EventHandler(this.btn_enc_Click_1);
            // 
            // btn_dec
            // 
            this.btn_dec.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_dec.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_dec.ForeColor = System.Drawing.Color.IndianRed;
            this.btn_dec.Location = new System.Drawing.Point(603, 384);
            this.btn_dec.Name = "btn_dec";
            this.btn_dec.Size = new System.Drawing.Size(104, 53);
            this.btn_dec.TabIndex = 15;
            this.btn_dec.Text = "Decrypt";
            this.btn_dec.UseVisualStyleBackColor = false;
            this.btn_dec.Click += new System.EventHandler(this.btn_dec_Click_1);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1.Location = new System.Drawing.Point(58, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(473, 27);
            this.label1.TabIndex = 14;
            this.label1.Text = "Enter text to encrypt or decrypt:";
            // 
            // rtb_input
            // 
            this.rtb_input.Location = new System.Drawing.Point(62, 93);
            this.rtb_input.Name = "rtb_input";
            this.rtb_input.Size = new System.Drawing.Size(387, 128);
            this.rtb_input.TabIndex = 13;
            this.rtb_input.Text = "";
            // 
            // txt_keybox
            // 
            this.txt_keybox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_keybox.Location = new System.Drawing.Point(550, 141);
            this.txt_keybox.Name = "txt_keybox";
            this.txt_keybox.Size = new System.Drawing.Size(172, 144);
            this.txt_keybox.TabIndex = 25;
            this.txt_keybox.Text = "";
            // 
            // btn_clear
            // 
            this.btn_clear.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_clear.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btn_clear.ForeColor = System.Drawing.Color.IndianRed;
            this.btn_clear.Location = new System.Drawing.Point(655, 18);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Size = new System.Drawing.Size(110, 36);
            this.btn_clear.TabIndex = 26;
            this.btn_clear.Text = "Clear";
            this.btn_clear.UseVisualStyleBackColor = false;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(807, 500);
            this.Controls.Add(this.btn_clear);
            this.Controls.Add(this.txt_keybox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btn_read);
            this.Controls.Add(this.btn_write);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.rtb_output);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_key);
            this.Controls.Add(this.btn_enc);
            this.Controls.Add(this.btn_dec);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rtb_input);
            this.Name = "Form1";
            this.Text = "PLAYFAIR";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_read;
        private System.Windows.Forms.Button btn_write;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox rtb_output;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_key;
        private System.Windows.Forms.Button btn_enc;
        private System.Windows.Forms.Button btn_dec;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox rtb_input;
        private System.Windows.Forms.RichTextBox txt_keybox;
        private System.Windows.Forms.Button btn_clear;
    }
}

