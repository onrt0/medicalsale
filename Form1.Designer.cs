namespace medicalsale
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.textid = new System.Windows.Forms.TextBox();
            this.textpassword = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.login = new System.Windows.Forms.Button();
            this.rbuser = new System.Windows.Forms.RadioButton();
            this.exit = new System.Windows.Forms.Button();
            this.rbadmin = new System.Windows.Forms.RadioButton();
            this.logon = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(212, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "账号";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // textid
            // 
            this.textid.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textid.Location = new System.Drawing.Point(280, 92);
            this.textid.Name = "textid";
            this.textid.Size = new System.Drawing.Size(257, 35);
            this.textid.TabIndex = 1;
            // 
            // textpassword
            // 
            this.textpassword.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textpassword.Location = new System.Drawing.Point(280, 148);
            this.textpassword.Name = "textpassword";
            this.textpassword.Size = new System.Drawing.Size(257, 35);
            this.textpassword.TabIndex = 3;
            this.textpassword.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(212, 151);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "密码";
            // 
            // login
            // 
            this.login.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.login.Location = new System.Drawing.Point(189, 304);
            this.login.Name = "login";
            this.login.Size = new System.Drawing.Size(125, 43);
            this.login.TabIndex = 4;
            this.login.Text = "登录";
            this.login.UseVisualStyleBackColor = true;
            this.login.Click += new System.EventHandler(this.button1_Click);
            // 
            // rbuser
            // 
            this.rbuser.AutoSize = true;
            this.rbuser.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rbuser.Location = new System.Drawing.Point(216, 234);
            this.rbuser.Name = "rbuser";
            this.rbuser.Size = new System.Drawing.Size(85, 28);
            this.rbuser.TabIndex = 5;
            this.rbuser.TabStop = true;
            this.rbuser.Text = "员工";
            this.rbuser.UseVisualStyleBackColor = true;
            // 
            // exit
            // 
            this.exit.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.exit.Location = new System.Drawing.Point(480, 304);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(125, 43);
            this.exit.TabIndex = 6;
            this.exit.Text = "退出";
            this.exit.UseVisualStyleBackColor = true;
            this.exit.Click += new System.EventHandler(this.exit_Click);
            // 
            // rbadmin
            // 
            this.rbadmin.AutoSize = true;
            this.rbadmin.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rbadmin.Location = new System.Drawing.Point(480, 234);
            this.rbadmin.Name = "rbadmin";
            this.rbadmin.Size = new System.Drawing.Size(85, 28);
            this.rbadmin.TabIndex = 7;
            this.rbadmin.TabStop = true;
            this.rbadmin.Text = "经理";
            this.rbadmin.UseVisualStyleBackColor = true;
            // 
            // logon
            // 
            this.logon.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.logon.Location = new System.Drawing.Point(663, 12);
            this.logon.Name = "logon";
            this.logon.Size = new System.Drawing.Size(125, 43);
            this.logon.TabIndex = 8;
            this.logon.Text = "注册";
            this.logon.UseVisualStyleBackColor = true;
            this.logon.Click += new System.EventHandler(this.logon_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.login;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.logon);
            this.Controls.Add(this.rbadmin);
            this.Controls.Add(this.exit);
            this.Controls.Add(this.rbuser);
            this.Controls.Add(this.login);
            this.Controls.Add(this.textpassword);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textid);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "药品销售系统";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textid;
        private System.Windows.Forms.TextBox textpassword;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rbuser;
        private System.Windows.Forms.Button exit;
        private System.Windows.Forms.RadioButton rbadmin;
        private System.Windows.Forms.Button logon;
        public System.Windows.Forms.Button login;
    }
}

