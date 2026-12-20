namespace Home_System
{
    partial class Dailypurchases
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
            this.dataDailypurchases = new System.Windows.Forms.DataGridView();
            this.butClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataDailypurchases)).BeginInit();
            this.SuspendLayout();
            // 
            // dataDailypurchases
            // 
            this.dataDailypurchases.AllowUserToAddRows = false;
            this.dataDailypurchases.AllowUserToDeleteRows = false;
            this.dataDailypurchases.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataDailypurchases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataDailypurchases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataDailypurchases.Location = new System.Drawing.Point(0, 38);
            this.dataDailypurchases.Name = "dataDailypurchases";
            this.dataDailypurchases.ReadOnly = true;
            this.dataDailypurchases.Size = new System.Drawing.Size(800, 412);
            this.dataDailypurchases.TabIndex = 0;
            // 
            // butClear
            // 
            this.butClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butClear.Location = new System.Drawing.Point(708, 4);
            this.butClear.Name = "butClear";
            this.butClear.Size = new System.Drawing.Size(80, 28);
            this.butClear.TabIndex = 18;
            this.butClear.Text = "Restart";
            this.butClear.UseVisualStyleBackColor = true;
            this.butClear.Click += new System.EventHandler(this.butClear_Click);
            // 
            // Dailypurchases
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.butClear);
            this.Controls.Add(this.dataDailypurchases);
            this.Name = "Dailypurchases";
            this.Text = "Daily purchases";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dataDailypurchases)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataDailypurchases;
        private System.Windows.Forms.Button butClear;
    }
}