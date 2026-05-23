namespace medicalsale
{
    partial class logon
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
            this.textname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textidcard = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textpsw = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textphone = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBoxsex = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.buttonlogon = new System.Windows.Forms.Button();
            this.buttoncancel = new System.Windows.Forms.Button();
            this.textpswcon = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textname
            // 
            this.textname.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textname.Location = new System.Drawing.Point(284, 129);
            this.textname.Name = "textname";
            this.textname.Size = new System.Drawing.Size(257, 35);
            this.textname.TabIndex = 7;
            this.textname.TextChanged += new System.EventHandler(this.textpassword_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(216, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 24);
            this.label2.TabIndex = 6;
            this.label2.Text = "姓名";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textidcard
            // 
            this.textidcard.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textidcard.Location = new System.Drawing.Point(284, 55);
            this.textidcard.Name = "textidcard";
            this.textidcard.Size = new System.Drawing.Size(257, 35);
            this.textidcard.TabIndex = 5;
            this.textidcard.TextChanged += new System.EventHandler(this.textid_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(191, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 24);
            this.label1.TabIndex = 4;
            this.label1.Text = "身份证";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // textpsw
            // 
            this.textpsw.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textpsw.Location = new System.Drawing.Point(284, 332);
            this.textpsw.Name = "textpsw";
            this.textpsw.Size = new System.Drawing.Size(257, 35);
            this.textpsw.TabIndex = 11;
            this.textpsw.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(216, 335);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 24);
            this.label3.TabIndex = 10;
            this.label3.Text = "密码";
            // 
            // textphone
            // 
            this.textphone.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textphone.Location = new System.Drawing.Point(284, 263);
            this.textphone.Name = "textphone";
            this.textphone.Size = new System.Drawing.Size(257, 35);
            this.textphone.TabIndex = 9;
            this.textphone.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(191, 266);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 24);
            this.label4.TabIndex = 8;
            this.label4.Text = "手机号";
            // 
            // comboBoxsex
            // 
            this.comboBoxsex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxsex.FormattingEnabled = true;
            this.comboBoxsex.Items.AddRange(new object[] {
            "男",
            "女"});
            this.comboBoxsex.Location = new System.Drawing.Point(284, 203);
            this.comboBoxsex.Name = "comboBoxsex";
            this.comboBoxsex.Size = new System.Drawing.Size(257, 26);
            this.comboBoxsex.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(216, 205);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 24);
            this.label5.TabIndex = 13;
            this.label5.Text = "性别";
            // 
            // buttonlogon
            // 
            this.buttonlogon.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonlogon.Location = new System.Drawing.Point(230, 509);
            this.buttonlogon.Name = "buttonlogon";
            this.buttonlogon.Size = new System.Drawing.Size(91, 47);
            this.buttonlogon.TabIndex = 14;
            this.buttonlogon.Text = "注册";
            this.buttonlogon.UseVisualStyleBackColor = true;
            this.buttonlogon.Click += new System.EventHandler(this.buttonlogon_Click);
            // 
            // buttoncancel
            // 
            this.buttoncancel.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttoncancel.Location = new System.Drawing.Point(464, 509);
            this.buttoncancel.Name = "buttoncancel";
            this.buttoncancel.Size = new System.Drawing.Size(96, 47);
            this.buttoncancel.TabIndex = 15;
            this.buttoncancel.Text = "取消";
            this.buttoncancel.UseVisualStyleBackColor = true;
            this.buttoncancel.Click += new System.EventHandler(this.buttoncancel_Click);
            // 
            // textpswcon
            // 
            this.textpswcon.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textpswcon.Location = new System.Drawing.Point(282, 405);
            this.textpswcon.Name = "textpswcon";
            this.textpswcon.Size = new System.Drawing.Size(257, 35);
            this.textpswcon.TabIndex = 17;
            this.textpswcon.UseSystemPasswordChar = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(166, 408);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 24);
            this.label6.TabIndex = 16;
            this.label6.Text = "确认密码";
            // 
            // logon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 634);
            this.Controls.Add(this.textpswcon);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.buttoncancel);
            this.Controls.Add(this.buttonlogon);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboBoxsex);
            this.Controls.Add(this.textpsw);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textphone);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textidcard);
            this.Controls.Add(this.label1);
            this.Name = "logon";
            this.Text = "logon";
            this.Load += new System.EventHandler(this.logon_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textidcard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textpsw;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textphone;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxsex;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button buttonlogon;
        private System.Windows.Forms.Button buttoncancel;
        private System.Windows.Forms.TextBox textpswcon;
        private System.Windows.Forms.Label label6;
    }
}