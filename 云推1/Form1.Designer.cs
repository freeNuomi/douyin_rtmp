namespace DouyinRtmp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserId = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblStreamUrl = new System.Windows.Forms.Label();
            this.txtStreamUrl = new System.Windows.Forms.TextBox();
            this.lblStreamKey = new System.Windows.Forms.Label();
            this.txtStreamKey = new System.Windows.Forms.TextBox();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.btnLoginDouyin = new System.Windows.Forms.Button();
            this.btnGetStreamCode = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.panelTop.Controls.Add(this.lblUserName);
            this.panelTop.Controls.Add(this.lblUserId);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(960, 100);
            this.panelTop.TabIndex = 0;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(30, 20);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(107, 26);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "请登录抖音";
            // 
            // lblUserId
            // 
            this.lblUserId.AutoSize = true;
            this.lblUserId.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblUserId.ForeColor = System.Drawing.Color.Gray;
            this.lblUserId.Location = new System.Drawing.Point(32, 55);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Size = new System.Drawing.Size(107, 20);
            this.lblUserId.TabIndex = 2;
            this.lblUserId.Text = "抖音号：未登录";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.panelMain.Controls.Add(this.lblStreamUrl);
            this.panelMain.Controls.Add(this.txtStreamUrl);
            this.panelMain.Controls.Add(this.lblStreamKey);
            this.panelMain.Controls.Add(this.txtStreamKey);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 100);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(960, 360);
            this.panelMain.TabIndex = 1;
            // 
            // lblStreamUrl
            // 
            this.lblStreamUrl.AutoSize = true;
            this.lblStreamUrl.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblStreamUrl.ForeColor = System.Drawing.Color.LightGray;
            this.lblStreamUrl.Location = new System.Drawing.Point(50, 60);
            this.lblStreamUrl.Name = "lblStreamUrl";
            this.lblStreamUrl.Size = new System.Drawing.Size(79, 20);
            this.lblStreamUrl.TabIndex = 0;
            this.lblStreamUrl.Text = "推流地址：";
            // 
            // txtStreamUrl
            // 
            this.txtStreamUrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.txtStreamUrl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStreamUrl.Font = new System.Drawing.Font("Consolas", 11F);
            this.txtStreamUrl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtStreamUrl.Location = new System.Drawing.Point(140, 57);
            this.txtStreamUrl.Name = "txtStreamUrl";
            this.txtStreamUrl.Size = new System.Drawing.Size(760, 25);
            this.txtStreamUrl.TabIndex = 1;
            // 
            // lblStreamKey
            // 
            this.lblStreamKey.AutoSize = true;
            this.lblStreamKey.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblStreamKey.ForeColor = System.Drawing.Color.LightGray;
            this.lblStreamKey.Location = new System.Drawing.Point(50, 110);
            this.lblStreamKey.Name = "lblStreamKey";
            this.lblStreamKey.Size = new System.Drawing.Size(79, 20);
            this.lblStreamKey.TabIndex = 2;
            this.lblStreamKey.Text = "推流密钥：";
            // 
            // txtStreamKey
            // 
            this.txtStreamKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.txtStreamKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStreamKey.Font = new System.Drawing.Font("Consolas", 11F);
            this.txtStreamKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtStreamKey.Location = new System.Drawing.Point(140, 107);
            this.txtStreamKey.Name = "txtStreamKey";
            this.txtStreamKey.Size = new System.Drawing.Size(760, 25);
            this.txtStreamKey.TabIndex = 3;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.panelBottom.Controls.Add(this.lblFeedback);
            this.panelBottom.Controls.Add(this.btnLoginDouyin);
            this.panelBottom.Controls.Add(this.btnGetStreamCode);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 460);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(960, 80);
            this.panelBottom.TabIndex = 2;
            // 
            // lblFeedback
            // 
            this.lblFeedback.AutoSize = true;
            this.lblFeedback.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblFeedback.ForeColor = System.Drawing.Color.Gray;
            this.lblFeedback.Location = new System.Drawing.Point(750, 32);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(199, 17);
            this.lblFeedback.TabIndex = 2;
            this.lblFeedback.Text = "技术交流群: 118761091";
            // 
            // btnLoginDouyin
            // 
            this.btnLoginDouyin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(44)))), ((int)(((byte)(85)))));
            this.btnLoginDouyin.FlatAppearance.BorderSize = 0;
            this.btnLoginDouyin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoginDouyin.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoginDouyin.ForeColor = System.Drawing.Color.White;
            this.btnLoginDouyin.Location = new System.Drawing.Point(340, 20);
            this.btnLoginDouyin.Name = "btnLoginDouyin";
            this.btnLoginDouyin.Size = new System.Drawing.Size(120, 40);
            this.btnLoginDouyin.TabIndex = 0;
            this.btnLoginDouyin.Text = "登录抖音";
            this.btnLoginDouyin.UseVisualStyleBackColor = false;
            this.btnLoginDouyin.Click += new System.EventHandler(this.btnLoginDouyin_Click);
            // 
            // btnGetStreamCode
            // 
            this.btnGetStreamCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnGetStreamCode.FlatAppearance.BorderSize = 0;
            this.btnGetStreamCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetStreamCode.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.btnGetStreamCode.ForeColor = System.Drawing.Color.White;
            this.btnGetStreamCode.Location = new System.Drawing.Point(500, 20);
            this.btnGetStreamCode.Name = "btnGetStreamCode";
            this.btnGetStreamCode.Size = new System.Drawing.Size(140, 40);
            this.btnGetStreamCode.TabIndex = 1;
            this.btnGetStreamCode.Text = "获取推流码";
            this.btnGetStreamCode.UseVisualStyleBackColor = false;
            this.btnGetStreamCode.Click += new System.EventHandler(this.btnGetStreamCode_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "小蚂蚁助播系统";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblStreamUrl;
        private System.Windows.Forms.TextBox txtStreamUrl;
        private System.Windows.Forms.Label lblStreamKey;
        private System.Windows.Forms.TextBox txtStreamKey;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnLoginDouyin;
        private System.Windows.Forms.Button btnGetStreamCode;
        private System.Windows.Forms.Label lblFeedback;
    }
}

