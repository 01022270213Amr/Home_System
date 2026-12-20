namespace Home_System
{
    partial class Bills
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
            this.DateBills = new System.Windows.Forms.DataGridView();
            this.Box_Bill = new System.Windows.Forms.ComboBox();
            this.Box_House = new System.Windows.Forms.ComboBox();
            this.Box_Category = new System.Windows.Forms.ComboBox();
            this.DueDate = new System.Windows.Forms.DateTimePicker();
            this.Status = new System.Windows.Forms.TextBox();
            this.butInsert = new System.Windows.Forms.Button();
            this.butUpdate = new System.Windows.Forms.Button();
            this.butDelete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.BillMonth = new System.Windows.Forms.DateTimePicker();
            this.Amount = new System.Windows.Forms.NumericUpDown();
            this.butClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DateBills)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Amount)).BeginInit();
            this.SuspendLayout();
            // 
            // DateBills
            // 
            this.DateBills.AllowUserToAddRows = false;
            this.DateBills.AllowUserToDeleteRows = false;
            this.DateBills.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DateBills.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DateBills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DateBills.Location = new System.Drawing.Point(20, 290);
            this.DateBills.MultiSelect = false;
            this.DateBills.Name = "DateBills";
            this.DateBills.ReadOnly = true;
            this.DateBills.RowHeadersVisible = false;
            this.DateBills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DateBills.Size = new System.Drawing.Size(760, 140);
            this.DateBills.TabIndex = 18;
            // 
            // Box_Bill
            // 
            this.Box_Bill.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_Bill.FormattingEnabled = true;
            this.Box_Bill.Location = new System.Drawing.Point(130, 20);
            this.Box_Bill.Name = "Box_Bill";
            this.Box_Bill.Size = new System.Drawing.Size(650, 21);
            this.Box_Bill.TabIndex = 1;
            this.Box_Bill.SelectedIndexChanged += new System.EventHandler(this.Box_Bill_SelectedIndexChanged);
            // 
            // Box_House
            // 
            this.Box_House.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_House.FormattingEnabled = true;
            this.Box_House.Location = new System.Drawing.Point(130, 52);
            this.Box_House.Name = "Box_House";
            this.Box_House.Size = new System.Drawing.Size(650, 21);
            this.Box_House.TabIndex = 3;
            // 
            // Box_Category
            // 
            this.Box_Category.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_Category.FormattingEnabled = true;
            this.Box_Category.Location = new System.Drawing.Point(130, 84);
            this.Box_Category.Name = "Box_Category";
            this.Box_Category.Size = new System.Drawing.Size(650, 21);
            this.Box_Category.TabIndex = 5;
            // 
            // DueDate
            // 
            this.DueDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DueDate.Location = new System.Drawing.Point(130, 180);
            this.DueDate.Name = "DueDate";
            this.DueDate.Size = new System.Drawing.Size(650, 20);
            this.DueDate.TabIndex = 11;
            // 
            // Status
            // 
            this.Status.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Status.Location = new System.Drawing.Point(130, 212);
            this.Status.Name = "Status";
            this.Status.Size = new System.Drawing.Size(650, 20);
            this.Status.TabIndex = 13;
            this.Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // butInsert
            // 
            this.butInsert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butInsert.Location = new System.Drawing.Point(518, 248);
            this.butInsert.Name = "butInsert";
            this.butInsert.Size = new System.Drawing.Size(80, 28);
            this.butInsert.TabIndex = 14;
            this.butInsert.Text = "Insert";
            this.butInsert.UseVisualStyleBackColor = true;
            this.butInsert.Click += new System.EventHandler(this.butInsert_Click);
            // 
            // butUpdate
            // 
            this.butUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butUpdate.Location = new System.Drawing.Point(608, 248);
            this.butUpdate.Name = "butUpdate";
            this.butUpdate.Size = new System.Drawing.Size(80, 28);
            this.butUpdate.TabIndex = 15;
            this.butUpdate.Text = "Update";
            this.butUpdate.UseVisualStyleBackColor = true;
            this.butUpdate.Click += new System.EventHandler(this.butUpdate_Click);
            // 
            // butDelete
            // 
            this.butDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butDelete.Location = new System.Drawing.Point(698, 248);
            this.butDelete.Name = "butDelete";
            this.butDelete.Size = new System.Drawing.Size(80, 28);
            this.butDelete.TabIndex = 16;
            this.butDelete.Text = "Delete";
            this.butDelete.UseVisualStyleBackColor = true;
            this.butDelete.Click += new System.EventHandler(this.butDelete_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bill ID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "House ID";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 21);
            this.label3.TabIndex = 4;
            this.label3.Text = "Category ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(20, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 21);
            this.label4.TabIndex = 6;
            this.label4.Text = "Bill Month";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(20, 148);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 21);
            this.label5.TabIndex = 8;
            this.label5.Text = "Amount";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(20, 180);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 21);
            this.label6.TabIndex = 10;
            this.label6.Text = "Due Date";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(20, 212);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 21);
            this.label7.TabIndex = 12;
            this.label7.Text = "Status";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // BillMonth
            // 
            this.BillMonth.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.BillMonth.Location = new System.Drawing.Point(130, 116);
            this.BillMonth.Name = "BillMonth";
            this.BillMonth.Size = new System.Drawing.Size(650, 20);
            this.BillMonth.TabIndex = 19;
            // 
            // Amount
            // 
            this.Amount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Amount.DecimalPlaces = 2;
            this.Amount.Location = new System.Drawing.Point(130, 148);
            this.Amount.Name = "Amount";
            this.Amount.Size = new System.Drawing.Size(650, 20);
            this.Amount.TabIndex = 20;
            this.Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // butClear
            // 
            this.butClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butClear.Location = new System.Drawing.Point(422, 248);
            this.butClear.Name = "butClear";
            this.butClear.Size = new System.Drawing.Size(80, 28);
            this.butClear.TabIndex = 24;
            this.butClear.Text = "Restart";
            this.butClear.UseVisualStyleBackColor = true;
            this.butClear.Click += new System.EventHandler(this.butClear_Click);
            // 
            // Bills
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.butClear);
            this.Controls.Add(this.Amount);
            this.Controls.Add(this.BillMonth);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.butDelete);
            this.Controls.Add(this.butUpdate);
            this.Controls.Add(this.butInsert);
            this.Controls.Add(this.Status);
            this.Controls.Add(this.DueDate);
            this.Controls.Add(this.Box_Category);
            this.Controls.Add(this.Box_House);
            this.Controls.Add(this.Box_Bill);
            this.Controls.Add(this.DateBills);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "Bills";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bills";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.DateBills)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Amount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DateBills;
        private System.Windows.Forms.ComboBox Box_Bill;
        private System.Windows.Forms.ComboBox Box_House;
        private System.Windows.Forms.ComboBox Box_Category;
        private System.Windows.Forms.DateTimePicker DueDate;
        private System.Windows.Forms.TextBox Status;
        private System.Windows.Forms.Button butInsert;
        private System.Windows.Forms.Button butUpdate;
        private System.Windows.Forms.Button butDelete;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker BillMonth;
        private System.Windows.Forms.NumericUpDown Amount;
        private System.Windows.Forms.Button butClear;
    }
}