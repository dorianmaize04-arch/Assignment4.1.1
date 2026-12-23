namespace Assignment4._1._1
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
            lblFirstName = new Label();
            lblLastName = new Label();
            lblMobilePhone = new Label();
            lblWorkPhone = new Label();
            lblAddress = new Label();
            label6 = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtMobilePhone = new TextBox();
            this.txtWorkPhone = new TextBox();
            this.txtAddress = new TextBox();
            txtSearch = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnShowAll = new Button();
            btnClear = new Button();
            dvgContacts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dvgContacts).BeginInit();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(12, 20);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(129, 32);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(12, 69);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(126, 32);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Last Name";
            // 
            // lblMobilePhone
            // 
            lblMobilePhone.AutoSize = true;
            lblMobilePhone.Location = new Point(21, 118);
            lblMobilePhone.Name = "lblMobilePhone";
            lblMobilePhone.Size = new Size(164, 32);
            lblMobilePhone.TabIndex = 2;
            lblMobilePhone.Text = "Mobile Phone";
            // 
            // lblWorkPhone
            // 
            lblWorkPhone.AutoSize = true;
            lblWorkPhone.Location = new Point(21, 169);
            lblWorkPhone.Name = "lblWorkPhone";
            lblWorkPhone.Size = new Size(144, 32);
            lblWorkPhone.TabIndex = 3;
            lblWorkPhone.Text = "Work Phone";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(21, 211);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(98, 32);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 259);
            label6.Name = "label6";
            label6.Size = new Size(78, 32);
            label6.TabIndex = 5;
            label6.Text = "label6";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(144, 27);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(200, 39);
            txtFirstName.TabIndex = 6;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(131, 76);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(200, 39);
            txtLastName.TabIndex = 7;
            // 
            // txtMobilePhone
            // 
            txtMobilePhone.Location = new Point(191, 121);
            txtMobilePhone.Name = "txtMobilePhone";
            txtMobilePhone.Size = new Size(200, 39);
            txtMobilePhone.TabIndex = 8;
            // 
            // txtWorkPhone
            // 
            this.txtWorkPhone.Location = new Point(171, 169);
            this.txtWorkPhone.Name = "txtWorkPhone";
            this.txtWorkPhone.Size = new Size(200, 39);
            this.txtWorkPhone.TabIndex = 9;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new Point(156, 214);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new Size(200, 39);
            this.txtAddress.TabIndex = 10;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(156, 259);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 39);
            txtSearch.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(376, 23);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 46);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add Contact";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(397, 87);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete Contact";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(397, 139);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 46);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(397, 191);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(150, 46);
            btnShowAll.TabIndex = 15;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(407, 252);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 46);
            btnClear.TabIndex = 16;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dvgContacts
            // 
            dvgContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgContacts.Location = new Point(46, 322);
            dvgContacts.Name = "dvgContacts";
            dvgContacts.RowHeadersWidth = 82;
            dvgContacts.Size = new Size(480, 300);
            dvgContacts.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 685);
            Controls.Add(dvgContacts);
            Controls.Add(btnClear);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtSearch);
            Controls.Add(this.txtAddress);
            Controls.Add(this.txtWorkPhone);
            Controls.Add(txtMobilePhone);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label6);
            Controls.Add(lblAddress);
            Controls.Add(lblWorkPhone);
            Controls.Add(lblMobilePhone);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dvgContacts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirstName;
        private Label lblLastName;
        private Label lblMobilePhone;
        private Label lblWorkPhone;
        private Label lblAddress;
        private Label label6;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtMobilePhone;
        private TextBox txtWorkPhone;
        private TextBox txtAddress;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnShowAll;
        private Button btnClear;
        private DataGridView dvgContacts;
    }
}
