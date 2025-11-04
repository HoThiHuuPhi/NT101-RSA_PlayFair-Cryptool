namespace App_Nhom4
{
    partial class RSA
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
            this.tb_EulerResult = new System.Windows.Forms.TextBox();
            this.tb_inputq = new System.Windows.Forms.TextBox();
            this.tb_inputp = new System.Windows.Forms.TextBox();
            this.Reset = new System.Windows.Forms.Button();
            this.Random = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.tb_ResultPrK = new System.Windows.Forms.TextBox();
            this.tb_ResultPuK = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tb_resultN = new System.Windows.Forms.TextBox();
            this.btn_calculateN = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.Import = new System.Windows.Forms.Button();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.Export = new System.Windows.Forms.Button();
            this.btn_Decrypt = new System.Windows.Forms.Button();
            this.btn_encrypt = new System.Windows.Forms.Button();
            this.tb_ouputResult = new System.Windows.Forms.RichTextBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.tb_messageInput = new System.Windows.Forms.RichTextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btn_calculateD = new System.Windows.Forms.Button();
            this.txt_d = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_key = new System.Windows.Forms.Button();
            this.txt_E = new System.Windows.Forms.TextBox();
            this.tb_ValuesOfE = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_find0 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox5.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tb_EulerResult
            // 
            this.tb_EulerResult.Location = new System.Drawing.Point(167, 33);
            this.tb_EulerResult.Margin = new System.Windows.Forms.Padding(2);
            this.tb_EulerResult.Name = "tb_EulerResult";
            this.tb_EulerResult.ReadOnly = true;
            this.tb_EulerResult.Size = new System.Drawing.Size(423, 22);
            this.tb_EulerResult.TabIndex = 1;
            // 
            // tb_inputq
            // 
            this.tb_inputq.Location = new System.Drawing.Point(73, 63);
            this.tb_inputq.Margin = new System.Windows.Forms.Padding(2);
            this.tb_inputq.Name = "tb_inputq";
            this.tb_inputq.Size = new System.Drawing.Size(168, 22);
            this.tb_inputq.TabIndex = 4;
            // 
            // tb_inputp
            // 
            this.tb_inputp.Location = new System.Drawing.Point(73, 28);
            this.tb_inputp.Margin = new System.Windows.Forms.Padding(2);
            this.tb_inputp.Name = "tb_inputp";
            this.tb_inputp.Size = new System.Drawing.Size(168, 22);
            this.tb_inputp.TabIndex = 3;
            // 
            // Reset
            // 
            this.Reset.BackColor = System.Drawing.Color.LightCoral;
            this.Reset.Location = new System.Drawing.Point(663, 9);
            this.Reset.Name = "Reset";
            this.Reset.Size = new System.Drawing.Size(75, 23);
            this.Reset.TabIndex = 13;
            this.Reset.Text = "Reset";
            this.Reset.UseVisualStyleBackColor = false;
            this.Reset.Click += new System.EventHandler(this.Reset_Click);
            // 
            // Random
            // 
            this.Random.BackColor = System.Drawing.Color.LightCoral;
            this.Random.Location = new System.Drawing.Point(572, 10);
            this.Random.Name = "Random";
            this.Random.Size = new System.Drawing.Size(75, 23);
            this.Random.TabIndex = 5;
            this.Random.Text = "Random Value";
            this.Random.UseVisualStyleBackColor = false;
            this.Random.Click += new System.EventHandler(this.Random_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.tb_ResultPrK);
            this.groupBox5.Controls.Add(this.tb_ResultPuK);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Location = new System.Drawing.Point(17, 398);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox5.Size = new System.Drawing.Size(721, 90);
            this.groupBox5.TabIndex = 12;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Step 5. Set public key and private key";
            // 
            // tb_ResultPrK
            // 
            this.tb_ResultPrK.Location = new System.Drawing.Point(146, 59);
            this.tb_ResultPrK.Margin = new System.Windows.Forms.Padding(2);
            this.tb_ResultPrK.Name = "tb_ResultPrK";
            this.tb_ResultPrK.Size = new System.Drawing.Size(279, 22);
            this.tb_ResultPrK.TabIndex = 3;
            // 
            // tb_ResultPuK
            // 
            this.tb_ResultPuK.Location = new System.Drawing.Point(139, 28);
            this.tb_ResultPuK.Margin = new System.Windows.Forms.Padding(2);
            this.tb_ResultPuK.Name = "tb_ResultPuK";
            this.tb_ResultPuK.Size = new System.Drawing.Size(279, 22);
            this.tb_ResultPuK.TabIndex = 2;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 61);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(122, 16);
            this.label9.TabIndex = 1;
            this.label9.Text = "Private Key {d , n} =";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 28);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 16);
            this.label8.TabIndex = 0;
            this.label8.Text = "Public Key {e , n} =";
            // 
            // tb_resultN
            // 
            this.tb_resultN.Location = new System.Drawing.Point(132, 94);
            this.tb_resultN.Margin = new System.Windows.Forms.Padding(2);
            this.tb_resultN.Name = "tb_resultN";
            this.tb_resultN.ReadOnly = true;
            this.tb_resultN.Size = new System.Drawing.Size(364, 22);
            this.tb_resultN.TabIndex = 2;
            // 
            // btn_calculateN
            // 
            this.btn_calculateN.BackColor = System.Drawing.Color.LightCoral;
            this.btn_calculateN.Location = new System.Drawing.Point(15, 92);
            this.btn_calculateN.Margin = new System.Windows.Forms.Padding(2);
            this.btn_calculateN.Name = "btn_calculateN";
            this.btn_calculateN.Size = new System.Drawing.Size(93, 25);
            this.btn_calculateN.TabIndex = 1;
            this.btn_calculateN.Text = "Calculate N";
            this.btn_calculateN.UseVisualStyleBackColor = false;
            this.btn_calculateN.Click += new System.EventHandler(this.btn_calculateN_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 63);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "q = ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 30);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "p = ";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.tabPage2.Controls.Add(this.Import);
            this.tabPage2.Controls.Add(this.groupBox7);
            this.tabPage2.Controls.Add(this.groupBox6);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(775, 589);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Encrypt / Decrypt";
            // 
            // Import
            // 
            this.Import.BackColor = System.Drawing.Color.LightCoral;
            this.Import.Location = new System.Drawing.Point(11, 236);
            this.Import.Name = "Import";
            this.Import.Size = new System.Drawing.Size(128, 23);
            this.Import.TabIndex = 2;
            this.Import.Text = "Import From File";
            this.Import.UseVisualStyleBackColor = false;
            this.Import.Click += new System.EventHandler(this.Import_Click);
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.Export);
            this.groupBox7.Controls.Add(this.btn_Decrypt);
            this.groupBox7.Controls.Add(this.btn_encrypt);
            this.groupBox7.Controls.Add(this.tb_ouputResult);
            this.groupBox7.Location = new System.Drawing.Point(7, 264);
            this.groupBox7.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox7.Size = new System.Drawing.Size(758, 280);
            this.groupBox7.TabIndex = 1;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Step 7: Display the encrypted or decrypted message based on the selected operatio" +
    "n";
            // 
            // Export
            // 
            this.Export.BackColor = System.Drawing.Color.LightCoral;
            this.Export.Location = new System.Drawing.Point(5, 72);
            this.Export.Name = "Export";
            this.Export.Size = new System.Drawing.Size(115, 23);
            this.Export.TabIndex = 3;
            this.Export.Text = "Export To File";
            this.Export.UseVisualStyleBackColor = false;
            this.Export.Click += new System.EventHandler(this.Export_Click);
            // 
            // btn_Decrypt
            // 
            this.btn_Decrypt.BackColor = System.Drawing.Color.LightCoral;
            this.btn_Decrypt.Location = new System.Drawing.Point(365, 28);
            this.btn_Decrypt.Margin = new System.Windows.Forms.Padding(2);
            this.btn_Decrypt.Name = "btn_Decrypt";
            this.btn_Decrypt.Size = new System.Drawing.Size(108, 38);
            this.btn_Decrypt.TabIndex = 2;
            this.btn_Decrypt.Text = "Decrypt";
            this.btn_Decrypt.UseVisualStyleBackColor = false;
            this.btn_Decrypt.Click += new System.EventHandler(this.btn_Decrypt_Click);
            // 
            // btn_encrypt
            // 
            this.btn_encrypt.BackColor = System.Drawing.Color.LightCoral;
            this.btn_encrypt.Location = new System.Drawing.Point(192, 28);
            this.btn_encrypt.Margin = new System.Windows.Forms.Padding(2);
            this.btn_encrypt.Name = "btn_encrypt";
            this.btn_encrypt.Size = new System.Drawing.Size(108, 38);
            this.btn_encrypt.TabIndex = 1;
            this.btn_encrypt.Text = "Encrypt";
            this.btn_encrypt.UseVisualStyleBackColor = false;
            this.btn_encrypt.Click += new System.EventHandler(this.btn_encrypt_Click);
            // 
            // tb_ouputResult
            // 
            this.tb_ouputResult.Location = new System.Drawing.Point(4, 100);
            this.tb_ouputResult.Margin = new System.Windows.Forms.Padding(2);
            this.tb_ouputResult.Name = "tb_ouputResult";
            this.tb_ouputResult.Size = new System.Drawing.Size(751, 168);
            this.tb_ouputResult.TabIndex = 0;
            this.tb_ouputResult.Text = "";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.tb_messageInput);
            this.groupBox6.Location = new System.Drawing.Point(7, 17);
            this.groupBox6.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox6.Size = new System.Drawing.Size(758, 214);
            this.groupBox6.TabIndex = 0;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Step 6: Enter the message to encrypt or decrypt. Input can be plaintext (for encr" +
    "yption) or a previously encrypted message (for decryption).";
            // 
            // tb_messageInput
            // 
            this.tb_messageInput.Location = new System.Drawing.Point(4, 42);
            this.tb_messageInput.Margin = new System.Windows.Forms.Padding(2);
            this.tb_messageInput.Name = "tb_messageInput";
            this.tb_messageInput.Size = new System.Drawing.Size(742, 163);
            this.tb_messageInput.TabIndex = 0;
            this.tb_messageInput.Text = "";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btn_calculateD);
            this.groupBox4.Controls.Add(this.txt_d);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Location = new System.Drawing.Point(17, 330);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox4.Size = new System.Drawing.Size(721, 64);
            this.groupBox4.TabIndex = 11;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Step 4. Calculate d such that d*e mod(θ(N) = 1";
            // 
            // btn_calculateD
            // 
            this.btn_calculateD.BackColor = System.Drawing.Color.LightCoral;
            this.btn_calculateD.Location = new System.Drawing.Point(15, 32);
            this.btn_calculateD.Name = "btn_calculateD";
            this.btn_calculateD.Size = new System.Drawing.Size(85, 23);
            this.btn_calculateD.TabIndex = 7;
            this.btn_calculateD.Text = "Caculate d";
            this.btn_calculateD.UseVisualStyleBackColor = false;
            this.btn_calculateD.Click += new System.EventHandler(this.btn_calculateD_Click);
            // 
            // txt_d
            // 
            this.txt_d.Location = new System.Drawing.Point(149, 33);
            this.txt_d.Margin = new System.Windows.Forms.Padding(2);
            this.txt_d.Name = "txt_d";
            this.txt_d.Size = new System.Drawing.Size(292, 22);
            this.txt_d.TabIndex = 6;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(110, 35);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(28, 16);
            this.label7.TabIndex = 5;
            this.label7.Text = "d = ";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_key);
            this.groupBox3.Controls.Add(this.txt_E);
            this.groupBox3.Controls.Add(this.tb_ValuesOfE);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(17, 236);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(721, 90);
            this.groupBox3.TabIndex = 10;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Step 3. Select e such that gcd(θ(N),e) = 1 and 1 < e < θ(N)";
            // 
            // btn_key
            // 
            this.btn_key.BackColor = System.Drawing.Color.LightCoral;
            this.btn_key.Location = new System.Drawing.Point(15, 56);
            this.btn_key.Name = "btn_key";
            this.btn_key.Size = new System.Drawing.Size(75, 23);
            this.btn_key.TabIndex = 4;
            this.btn_key.Text = "Enter E";
            this.btn_key.UseVisualStyleBackColor = false;
            this.btn_key.Click += new System.EventHandler(this.btn_key_Click);
            // 
            // txt_E
            // 
            this.txt_E.Location = new System.Drawing.Point(113, 57);
            this.txt_E.Margin = new System.Windows.Forms.Padding(2);
            this.txt_E.Name = "txt_E";
            this.txt_E.Size = new System.Drawing.Size(278, 22);
            this.txt_E.TabIndex = 3;
            // 
            // tb_ValuesOfE
            // 
            this.tb_ValuesOfE.Location = new System.Drawing.Point(149, 26);
            this.tb_ValuesOfE.Margin = new System.Windows.Forms.Padding(2);
            this.tb_ValuesOfE.Name = "tb_ValuesOfE";
            this.tb_ValuesOfE.ReadOnly = true;
            this.tb_ValuesOfE.Size = new System.Drawing.Size(535, 22);
            this.tb_ValuesOfE.TabIndex = 1;
            this.tb_ValuesOfE.TextChanged += new System.EventHandler(this.tb_ValuesOfE_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 28);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 16);
            this.label5.TabIndex = 0;
            this.label5.Text = "Suggest Value of e";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(110, 36);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "θ(N) =";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_find0);
            this.groupBox2.Controls.Add(this.tb_EulerResult);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(17, 168);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(721, 64);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Step 2. Find θ(N) which is (p-1) * (q-1)";
            // 
            // btn_find0
            // 
            this.btn_find0.BackColor = System.Drawing.Color.LightCoral;
            this.btn_find0.Location = new System.Drawing.Point(15, 29);
            this.btn_find0.Name = "btn_find0";
            this.btn_find0.Size = new System.Drawing.Size(90, 23);
            this.btn_find0.TabIndex = 2;
            this.btn_find0.Text = "Find0";
            this.btn_find0.UseVisualStyleBackColor = false;
            this.btn_find0.Click += new System.EventHandler(this.btn_find0_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tb_inputq);
            this.groupBox1.Controls.Add(this.tb_inputp);
            this.groupBox1.Controls.Add(this.tb_resultN);
            this.groupBox1.Controls.Add(this.btn_calculateN);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.groupBox1.Location = new System.Drawing.Point(17, 37);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(721, 127);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "STEP 1: Calculate N which is a product of two distinct prime numbers p and q";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(-4, 1);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(783, 618);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.tabPage1.Controls.Add(this.Reset);
            this.tabPage1.Controls.Add(this.Random);
            this.tabPage1.Controls.Add(this.groupBox5);
            this.tabPage1.Controls.Add(this.groupBox4);
            this.tabPage1.Controls.Add(this.groupBox3);
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(775, 589);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Enter RSA Parameters";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(293, 10);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(160, 25);
            this.label3.TabIndex = 8;
            this.label3.Text = "RSA Calculator";
            // 
            // RSA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(775, 620);
            this.Controls.Add(this.tabControl1);
            this.Name = "RSA";
            this.Text = "RSA";
            this.Load += new System.EventHandler(this.RSA_Load);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox tb_EulerResult;
        private System.Windows.Forms.TextBox tb_inputq;
        private System.Windows.Forms.TextBox tb_inputp;
        private System.Windows.Forms.Button Reset;
        private System.Windows.Forms.Button Random;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox tb_ResultPrK;
        private System.Windows.Forms.TextBox tb_ResultPuK;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tb_resultN;
        private System.Windows.Forms.Button btn_calculateN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button Import;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Button Export;
        private System.Windows.Forms.Button btn_Decrypt;
        private System.Windows.Forms.Button btn_encrypt;
        private System.Windows.Forms.RichTextBox tb_ouputResult;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.RichTextBox tb_messageInput;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btn_calculateD;
        private System.Windows.Forms.TextBox txt_d;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_key;
        private System.Windows.Forms.TextBox txt_E;
        private System.Windows.Forms.TextBox tb_ValuesOfE;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_find0;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label3;
    }
}