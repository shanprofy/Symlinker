namespace Symlinker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtDestination = new TextBox();
            btnBrowseDestination = new Button();
            txtSource = new TextBox();
            btnBrowseSource = new Button();
            btnCreateSymlink = new Button();
            lblStatus = new Label();
            lblDestination = new Label();
            lblSource = new Label();
            SuspendLayout();
            // 
            // txtDestination
            // 
            txtDestination.Location = new Point(12, 82);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(353, 23);
            txtDestination.TabIndex = 2;
            // 
            // btnBrowseDestination
            // 
            btnBrowseDestination.Location = new Point(371, 80);
            btnBrowseDestination.Name = "btnBrowseDestination";
            btnBrowseDestination.Size = new Size(120, 25);
            btnBrowseDestination.TabIndex = 3;
            btnBrowseDestination.Text = "Browse...";
            btnBrowseDestination.UseVisualStyleBackColor = true;
            btnBrowseDestination.Click += btnBrowseDestination_Click;
            // 
            // txtSource
            // 
            txtSource.Location = new Point(12, 30);
            txtSource.Name = "txtSource";
            txtSource.Size = new Size(353, 23);
            txtSource.TabIndex = 0;
            // 
            // btnBrowseSource
            // 
            btnBrowseSource.Location = new Point(371, 28);
            btnBrowseSource.Name = "btnBrowseSource";
            btnBrowseSource.Size = new Size(120, 25);
            btnBrowseSource.TabIndex = 1;
            btnBrowseSource.Text = "Browse...";
            btnBrowseSource.UseVisualStyleBackColor = true;
            btnBrowseSource.Click += btnBrowseSource_Click;
            // 
            // btnCreateSymlink
            // 
            btnCreateSymlink.Location = new Point(12, 124);
            btnCreateSymlink.Name = "btnCreateSymlink";
            btnCreateSymlink.Size = new Size(120, 30);
            btnCreateSymlink.TabIndex = 4;
            btnCreateSymlink.Text = "Create Symlink";
            btnCreateSymlink.UseVisualStyleBackColor = true;
            btnCreateSymlink.Click += btnCreateSymlink_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 170);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            lblStatus.TabIndex = 5;
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Location = new Point(12, 62);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(70, 15);
            lblDestination.TabIndex = 7;
            lblDestination.Text = "Destination:";
            // 
            // lblSource
            // 
            lblSource.AutoSize = true;
            lblSource.Location = new Point(12, 9);
            lblSource.Name = "lblSource";
            lblSource.Size = new Size(46, 15);
            lblSource.TabIndex = 6;
            lblSource.Text = "Source:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(505, 210);
            Controls.Add(txtSource);
            Controls.Add(lblStatus);
            Controls.Add(btnCreateSymlink);
            Controls.Add(btnBrowseDestination);
            Controls.Add(txtDestination);
            Controls.Add(lblDestination);
            Controls.Add(btnBrowseSource);
            Controls.Add(lblSource);
            Name = "Form1";
            Text = "Symlinker";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtDestination;
        private System.Windows.Forms.Button btnBrowseDestination;
        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.Button btnBrowseSource;
        private System.Windows.Forms.Button btnCreateSymlink;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.Label lblSource;
    }
}
