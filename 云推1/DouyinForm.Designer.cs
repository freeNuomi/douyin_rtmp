namespace DouyinRtmp
{
    partial class DouyinForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DouyinForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.Close_button = new System.Windows.Forms.Button();
            this.yes_button = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.douyinWebView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.douyinWebView)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.Close_button);
            this.panel1.Controls.Add(this.yes_button);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 361);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 89);
            this.panel1.TabIndex = 0;
            // 
            // Close_button
            // 
            this.Close_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.Close_button.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close_button.Location = new System.Drawing.Point(678, 21);
            this.Close_button.Name = "Close_button";
            this.Close_button.Size = new System.Drawing.Size(94, 48);
            this.Close_button.TabIndex = 0;
            this.Close_button.Text = "关闭";
            this.Close_button.UseVisualStyleBackColor = true;
            this.Close_button.Click += new System.EventHandler(this.Close_button_Click);
            // 
            // yes_button
            // 
            this.yes_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.yes_button.Location = new System.Drawing.Point(563, 21);
            this.yes_button.Name = "yes_button";
            this.yes_button.Size = new System.Drawing.Size(94, 48);
            this.yes_button.TabIndex = 0;
            this.yes_button.Text = "确定";
            this.yes_button.UseVisualStyleBackColor = true;
            this.yes_button.Click += new System.EventHandler(this.yes_button_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.douyinWebView);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 361);
            this.panel2.TabIndex = 1;
            // 
            // douyinWebView
            // 
            this.douyinWebView.AllowExternalDrop = true;
            this.douyinWebView.CreationProperties = null;
            this.douyinWebView.DefaultBackgroundColor = System.Drawing.Color.White;
            this.douyinWebView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.douyinWebView.Location = new System.Drawing.Point(0, 0);
            this.douyinWebView.Name = "douyinWebView";
            this.douyinWebView.Size = new System.Drawing.Size(800, 361);
            this.douyinWebView.Source = new System.Uri("https://www.douyin.com/user/self", System.UriKind.Absolute);
            this.douyinWebView.TabIndex = 0;
            this.douyinWebView.ZoomFactor = 1D;
            // 
            // DouyinForm
            // 
            this.AcceptButton = this.yes_button;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.Close_button;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "DouyinForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "抖音登录";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.douyinWebView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private Microsoft.Web.WebView2.WinForms.WebView2 douyinWebView;
        private System.Windows.Forms.Button Close_button;
        private System.Windows.Forms.Button yes_button;
    }
}
