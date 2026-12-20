namespace Home_System
{
    partial class Payments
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
            this.dataPayment = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.butDelete = new System.Windows.Forms.Button();
            this.butUpdate = new System.Windows.Forms.Button();
            this.butInsert = new System.Windows.Forms.Button();
            this.textNotes = new System.Windows.Forms.TextBox();
            this.Box_Member = new System.Windows.Forms.ComboBox();
            this.Box_Bill = new System.Windows.Forms.ComboBox();
            this.Box_Payment = new System.Windows.Forms.ComboBox();
            this.textMethod = new System.Windows.Forms.TextBox();
            this.textAmount = new System.Windows.Forms.NumericUpDown();
            this.butClear = new System.Windows.Forms.Button();
            this.Box_Manth = new System.Windows.Forms.ComboBox();
            this.Box_year = new System.Windows.Forms.ComboBox();
            this.Box_Houers = new System.Windows.Forms.ComboBox();
            this.Box_Mentes = new System.Windows.Forms.ComboBox();
            this.Box_tt = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.Box_Date = new System.Windows.Forms.ComboBox();
            this.pickPayment = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAmount)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataPayment
            // 
            this.dataPayment.AllowUserToAddRows = false;
            this.dataPayment.AllowUserToDeleteRows = false;
            this.dataPayment.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataPayment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataPayment.Location = new System.Drawing.Point(20, 325);
            this.dataPayment.MultiSelect = false;
            this.dataPayment.Name = "dataPayment";
            this.dataPayment.ReadOnly = true;
            this.dataPayment.RowHeadersVisible = false;
            this.dataPayment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataPayment.Size = new System.Drawing.Size(763, 215);
            this.dataPayment.TabIndex = 18;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(20, 249);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(110, 21);
            this.label7.TabIndex = 12;
            this.label7.Text = "Notes";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(20, 217);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 21);
            this.label6.TabIndex = 10;
            this.label6.Text = "Payment Method";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(20, 185);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 21);
            this.label5.TabIndex = 8;
            this.label5.Text = "Amount Paid";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(51, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 21);
            this.label4.TabIndex = 6;
            this.label4.Text = "Payment Date";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 21);
            this.label3.TabIndex = 4;
            this.label3.Text = "Member ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "Bill ID";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Payment ID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // butDelete
            // 
            this.butDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butDelete.Location = new System.Drawing.Point(698, 284);
            this.butDelete.Name = "butDelete";
            this.butDelete.Size = new System.Drawing.Size(80, 28);
            this.butDelete.TabIndex = 16;
            this.butDelete.Text = "Delete";
            this.butDelete.UseVisualStyleBackColor = true;
            this.butDelete.Click += new System.EventHandler(this.butDelete_Click);
            // 
            // butUpdate
            // 
            this.butUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butUpdate.Location = new System.Drawing.Point(608, 284);
            this.butUpdate.Name = "butUpdate";
            this.butUpdate.Size = new System.Drawing.Size(80, 28);
            this.butUpdate.TabIndex = 15;
            this.butUpdate.Text = "Update";
            this.butUpdate.UseVisualStyleBackColor = true;
            this.butUpdate.Click += new System.EventHandler(this.butUpdate_Click);
            // 
            // butInsert
            // 
            this.butInsert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butInsert.Location = new System.Drawing.Point(518, 284);
            this.butInsert.Name = "butInsert";
            this.butInsert.Size = new System.Drawing.Size(80, 28);
            this.butInsert.TabIndex = 14;
            this.butInsert.Text = "Insert";
            this.butInsert.UseVisualStyleBackColor = true;
            this.butInsert.Click += new System.EventHandler(this.butInsert_Click);
            // 
            // textNotes
            // 
            this.textNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textNotes.Location = new System.Drawing.Point(140, 249);
            this.textNotes.Name = "textNotes";
            this.textNotes.Size = new System.Drawing.Size(643, 20);
            this.textNotes.TabIndex = 13;
            this.textNotes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Box_Member
            // 
            this.Box_Member.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_Member.FormattingEnabled = true;
            this.Box_Member.Location = new System.Drawing.Point(140, 84);
            this.Box_Member.Name = "Box_Member";
            this.Box_Member.Size = new System.Drawing.Size(643, 21);
            this.Box_Member.TabIndex = 5;
            // 
            // Box_Bill
            // 
            this.Box_Bill.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_Bill.FormattingEnabled = true;
            this.Box_Bill.Location = new System.Drawing.Point(140, 52);
            this.Box_Bill.Name = "Box_Bill";
            this.Box_Bill.Size = new System.Drawing.Size(643, 21);
            this.Box_Bill.TabIndex = 3;
            // 
            // Box_Payment
            // 
            this.Box_Payment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_Payment.FormattingEnabled = true;
            this.Box_Payment.Location = new System.Drawing.Point(140, 20);
            this.Box_Payment.Name = "Box_Payment";
            this.Box_Payment.Size = new System.Drawing.Size(643, 21);
            this.Box_Payment.TabIndex = 1;
            this.Box_Payment.SelectedIndexChanged += new System.EventHandler(this.Box_Payment_SelectedIndexChanged);
            // 
            // textMethod
            // 
            this.textMethod.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textMethod.Location = new System.Drawing.Point(140, 217);
            this.textMethod.Name = "textMethod";
            this.textMethod.Size = new System.Drawing.Size(643, 20);
            this.textMethod.TabIndex = 11;
            this.textMethod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textAmount
            // 
            this.textAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textAmount.DecimalPlaces = 2;
            this.textAmount.Location = new System.Drawing.Point(140, 185);
            this.textAmount.Name = "textAmount";
            this.textAmount.Size = new System.Drawing.Size(643, 20);
            this.textAmount.TabIndex = 19;
            this.textAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // butClear
            // 
            this.butClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butClear.Location = new System.Drawing.Point(422, 284);
            this.butClear.Name = "butClear";
            this.butClear.Size = new System.Drawing.Size(80, 28);
            this.butClear.TabIndex = 20;
            this.butClear.Text = "Restart";
            this.butClear.UseVisualStyleBackColor = true;
            this.butClear.Click += new System.EventHandler(this.butClear_Click);
            // 
            // Box_Manth
            // 
            this.Box_Manth.FormattingEnabled = true;
            this.Box_Manth.Location = new System.Drawing.Point(197, 12);
            this.Box_Manth.Name = "Box_Manth";
            this.Box_Manth.Size = new System.Drawing.Size(96, 21);
            this.Box_Manth.TabIndex = 24;
            // 
            // Box_year
            // 
            this.Box_year.FormattingEnabled = true;
            this.Box_year.Location = new System.Drawing.Point(299, 12);
            this.Box_year.Name = "Box_year";
            this.Box_year.Size = new System.Drawing.Size(96, 21);
            this.Box_year.TabIndex = 23;
            // 
            // Box_Houers
            // 
            this.Box_Houers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_Houers.FormattingEnabled = true;
            this.Box_Houers.Location = new System.Drawing.Point(417, 12);
            this.Box_Houers.Name = "Box_Houers";
            this.Box_Houers.Size = new System.Drawing.Size(96, 21);
            this.Box_Houers.TabIndex = 23;
            // 
            // Box_Mentes
            // 
            this.Box_Mentes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_Mentes.FormattingEnabled = true;
            this.Box_Mentes.Location = new System.Drawing.Point(525, 12);
            this.Box_Mentes.Name = "Box_Mentes";
            this.Box_Mentes.Size = new System.Drawing.Size(96, 21);
            this.Box_Mentes.TabIndex = 23;
            // 
            // Box_tt
            // 
            this.Box_tt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Box_tt.FormattingEnabled = true;
            this.Box_tt.Location = new System.Drawing.Point(629, 12);
            this.Box_tt.Name = "Box_tt";
            this.Box_tt.Size = new System.Drawing.Size(96, 21);
            this.Box_tt.TabIndex = 23;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(401, 16);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(9, 13);
            this.label9.TabIndex = 25;
            this.label9.Text = "|";
            // 
            // Box_Date
            // 
            this.Box_Date.FormattingEnabled = true;
            this.Box_Date.Location = new System.Drawing.Point(95, 12);
            this.Box_Date.Name = "Box_Date";
            this.Box_Date.Size = new System.Drawing.Size(96, 21);
            this.Box_Date.TabIndex = 25;
            // 
            // pickPayment
            // 
            this.pickPayment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pickPayment.Location = new System.Drawing.Point(6, 50);
            this.pickPayment.Name = "pickPayment";
            this.pickPayment.Size = new System.Drawing.Size(732, 24);
            this.pickPayment.TabIndex = 21;
            this.pickPayment.Text = "yyyy-MM-dd hh:mm:ss tt";
            this.pickPayment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.pickPayment);
            this.groupBox1.Controls.Add(this.Box_Date);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.Box_tt);
            this.groupBox1.Controls.Add(this.Box_Mentes);
            this.groupBox1.Controls.Add(this.Box_Houers);
            this.groupBox1.Controls.Add(this.Box_year);
            this.groupBox1.Controls.Add(this.Box_Manth);
            this.groupBox1.Location = new System.Drawing.Point(39, 102);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(744, 77);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Date time";
            // 
            // Payments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 560);
            this.Controls.Add(this.butClear);
            this.Controls.Add(this.textAmount);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.butDelete);
            this.Controls.Add(this.butUpdate);
            this.Controls.Add(this.butInsert);
            this.Controls.Add(this.textMethod);
            this.Controls.Add(this.textNotes);
            this.Controls.Add(this.Box_Member);
            this.Controls.Add(this.Box_Bill);
            this.Controls.Add(this.Box_Payment);
            this.Controls.Add(this.dataPayment);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "Payments";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dataPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAmount)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataPayment;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button butDelete;
        private System.Windows.Forms.Button butUpdate;
        private System.Windows.Forms.Button butInsert;
        private System.Windows.Forms.TextBox textNotes;
        private System.Windows.Forms.ComboBox Box_Member;
        private System.Windows.Forms.ComboBox Box_Bill;
        private System.Windows.Forms.ComboBox Box_Payment;
        private System.Windows.Forms.TextBox textMethod;
        private System.Windows.Forms.NumericUpDown textAmount;
        private System.Windows.Forms.Button butClear;
        private System.Windows.Forms.ComboBox Box_Manth;
        private System.Windows.Forms.ComboBox Box_year;
        private System.Windows.Forms.ComboBox Box_Houers;
        private System.Windows.Forms.ComboBox Box_Mentes;
        private System.Windows.Forms.ComboBox Box_tt;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox Box_Date;
        private System.Windows.Forms.Label pickPayment;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}