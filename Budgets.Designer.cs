namespace Home_System
{
    partial class Budgets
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
            this.Box_House = new System.Windows.Forms.ComboBox();
            this.dataBudget = new System.Windows.Forms.DataGridView();
            this.butDelete = new System.Windows.Forms.Button();
            this.butUpdate = new System.Windows.Forms.Button();
            this.butInsert = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Box_Budget = new System.Windows.Forms.ComboBox();
            this.Box_Date = new System.Windows.Forms.ComboBox();
            this.Box_Manth = new System.Windows.Forms.ComboBox();
            this.Box_year = new System.Windows.Forms.ComboBox();
            this.textMonth = new System.Windows.Forms.Label();
            this.butClear = new System.Windows.Forms.Button();
            this.textAmount = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.dataBudget)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // Box_House
            // 
            this.Box_House.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_House.FormattingEnabled = true;
            this.Box_House.Location = new System.Drawing.Point(148, 45);
            this.Box_House.Name = "Box_House";
            this.Box_House.Size = new System.Drawing.Size(640, 21);
            this.Box_House.TabIndex = 12;
            // 
            // dataBudget
            // 
            this.dataBudget.AllowUserToAddRows = false;
            this.dataBudget.AllowUserToDeleteRows = false;
            this.dataBudget.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataBudget.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataBudget.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataBudget.Location = new System.Drawing.Point(20, 204);
            this.dataBudget.MultiSelect = false;
            this.dataBudget.Name = "dataBudget";
            this.dataBudget.ReadOnly = true;
            this.dataBudget.RowHeadersVisible = false;
            this.dataBudget.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataBudget.Size = new System.Drawing.Size(760, 226);
            this.dataBudget.TabIndex = 21;
            // 
            // butDelete
            // 
            this.butDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butDelete.Location = new System.Drawing.Point(703, 171);
            this.butDelete.Name = "butDelete";
            this.butDelete.Size = new System.Drawing.Size(80, 28);
            this.butDelete.TabIndex = 19;
            this.butDelete.Text = "Delete";
            this.butDelete.UseVisualStyleBackColor = true;
            this.butDelete.Click += new System.EventHandler(this.butDelete_Click);
            // 
            // butUpdate
            // 
            this.butUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butUpdate.Location = new System.Drawing.Point(613, 171);
            this.butUpdate.Name = "butUpdate";
            this.butUpdate.Size = new System.Drawing.Size(80, 28);
            this.butUpdate.TabIndex = 18;
            this.butUpdate.Text = "Update";
            this.butUpdate.UseVisualStyleBackColor = true;
            this.butUpdate.Click += new System.EventHandler(this.butUpdate_Click);
            // 
            // butInsert
            // 
            this.butInsert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butInsert.Location = new System.Drawing.Point(523, 171);
            this.butInsert.Name = "butInsert";
            this.butInsert.Size = new System.Drawing.Size(80, 28);
            this.butInsert.TabIndex = 17;
            this.butInsert.Text = "Insert";
            this.butInsert.UseVisualStyleBackColor = true;
            this.butInsert.Click += new System.EventHandler(this.butInsert_Click);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(28, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 21);
            this.label3.TabIndex = 15;
            this.label3.Text = "Budget Amount";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(28, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 21);
            this.label2.TabIndex = 13;
            this.label2.Text = "Budget Month";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(28, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 21);
            this.label1.TabIndex = 11;
            this.label1.Text = "House ID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(28, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 21);
            this.label4.TabIndex = 11;
            this.label4.Text = "Budget ID";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Box_Budget
            // 
            this.Box_Budget.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_Budget.FormattingEnabled = true;
            this.Box_Budget.Location = new System.Drawing.Point(148, 12);
            this.Box_Budget.Name = "Box_Budget";
            this.Box_Budget.Size = new System.Drawing.Size(640, 21);
            this.Box_Budget.TabIndex = 12;
            this.Box_Budget.SelectedIndexChanged += new System.EventHandler(this.Box_Budget_SelectedIndexChanged);
            // 
            // Box_Date
            // 
            this.Box_Date.FormattingEnabled = true;
            this.Box_Date.Location = new System.Drawing.Point(148, 77);
            this.Box_Date.Name = "Box_Date";
            this.Box_Date.Size = new System.Drawing.Size(178, 21);
            this.Box_Date.TabIndex = 22;
            // 
            // Box_Manth
            // 
            this.Box_Manth.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_Manth.FormattingEnabled = true;
            this.Box_Manth.Location = new System.Drawing.Point(332, 77);
            this.Box_Manth.Name = "Box_Manth";
            this.Box_Manth.Size = new System.Drawing.Size(216, 21);
            this.Box_Manth.TabIndex = 22;
            // 
            // Box_year
            // 
            this.Box_year.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_year.FormattingEnabled = true;
            this.Box_year.Location = new System.Drawing.Point(554, 77);
            this.Box_year.Name = "Box_year";
            this.Box_year.Size = new System.Drawing.Size(234, 21);
            this.Box_year.TabIndex = 22;
            // 
            // textMonth
            // 
            this.textMonth.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textMonth.Location = new System.Drawing.Point(20, 106);
            this.textMonth.Name = "textMonth";
            this.textMonth.Size = new System.Drawing.Size(768, 23);
            this.textMonth.TabIndex = 23;
            this.textMonth.Text = "yyyy-MM-dd";
            this.textMonth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // butClear
            // 
            this.butClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butClear.Location = new System.Drawing.Point(425, 171);
            this.butClear.Name = "butClear";
            this.butClear.Size = new System.Drawing.Size(80, 28);
            this.butClear.TabIndex = 17;
            this.butClear.Text = "Restart";
            this.butClear.UseVisualStyleBackColor = true;
            this.butClear.Click += new System.EventHandler(this.butClear_Click);
            // 
            // textAmount
            // 
            this.textAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textAmount.DecimalPlaces = 2;
            this.textAmount.Location = new System.Drawing.Point(148, 139);
            this.textAmount.Name = "textAmount";
            this.textAmount.Size = new System.Drawing.Size(640, 20);
            this.textAmount.TabIndex = 24;
            this.textAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Budgets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textAmount);
            this.Controls.Add(this.textMonth);
            this.Controls.Add(this.Box_year);
            this.Controls.Add(this.Box_Manth);
            this.Controls.Add(this.Box_Date);
            this.Controls.Add(this.Box_Budget);
            this.Controls.Add(this.Box_House);
            this.Controls.Add(this.dataBudget);
            this.Controls.Add(this.butDelete);
            this.Controls.Add(this.butUpdate);
            this.Controls.Add(this.butClear);
            this.Controls.Add(this.butInsert);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Budgets";
            this.Text = "Budgets";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dataBudget)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAmount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox Box_House;
        private System.Windows.Forms.DataGridView dataBudget;
        private System.Windows.Forms.Button butDelete;
        private System.Windows.Forms.Button butUpdate;
        private System.Windows.Forms.Button butInsert;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox Box_Budget;
        private System.Windows.Forms.ComboBox Box_Date;
        private System.Windows.Forms.ComboBox Box_Manth;
        private System.Windows.Forms.ComboBox Box_year;
        private System.Windows.Forms.Label textMonth;
        private System.Windows.Forms.Button butClear;
        private System.Windows.Forms.NumericUpDown textAmount;
    }
}