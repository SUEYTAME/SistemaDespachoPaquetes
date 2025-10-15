namespace SistemaDespachoPaquetes
{
    partial class Form1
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
            this.lblArrivedAt = new System.Windows.Forms.Label();
            this.txtArrivedAt = new System.Windows.Forms.TextBox();
            this.gbPackageInfo = new System.Windows.Forms.GroupBox();
            this.txtZip = new System.Windows.Forms.TextBox();
            this.cmbState = new System.Windows.Forms.ComboBox();
            this.lblZip = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtPackageID = new System.Windows.Forms.TextBox();
            this.lblPackageID = new System.Windows.Forms.Label();
            this.gbPackagesByState = new System.Windows.Forms.GroupBox();
            this.cmbFilterState = new System.Windows.Forms.ComboBox();
            this.lstPackages = new System.Windows.Forms.ListBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnScanNew = new System.Windows.Forms.Button();
            this.gbPackageInfo.SuspendLayout();
            this.gbPackagesByState.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblArrivedAt
            // 
            this.lblArrivedAt.AutoSize = true;
            this.lblArrivedAt.Location = new System.Drawing.Point(31, 29);
            this.lblArrivedAt.Name = "lblArrivedAt";
            this.lblArrivedAt.Size = new System.Drawing.Size(67, 16);
            this.lblArrivedAt.TabIndex = 0;
            this.lblArrivedAt.Text = "Arrived at:";
            // 
            // txtArrivedAt
            // 
            this.txtArrivedAt.Location = new System.Drawing.Point(116, 29);
            this.txtArrivedAt.Name = "txtArrivedAt";
            this.txtArrivedAt.Size = new System.Drawing.Size(329, 22);
            this.txtArrivedAt.TabIndex = 1;
            // 
            // gbPackageInfo
            // 
            this.gbPackageInfo.Controls.Add(this.txtZip);
            this.gbPackageInfo.Controls.Add(this.cmbState);
            this.gbPackageInfo.Controls.Add(this.lblZip);
            this.gbPackageInfo.Controls.Add(this.lblState);
            this.gbPackageInfo.Controls.Add(this.txtCity);
            this.gbPackageInfo.Controls.Add(this.lblCity);
            this.gbPackageInfo.Controls.Add(this.txtAddress);
            this.gbPackageInfo.Controls.Add(this.lblAddress);
            this.gbPackageInfo.Controls.Add(this.txtPackageID);
            this.gbPackageInfo.Controls.Add(this.lblPackageID);
            this.gbPackageInfo.Location = new System.Drawing.Point(43, 128);
            this.gbPackageInfo.Name = "gbPackageInfo";
            this.gbPackageInfo.Size = new System.Drawing.Size(703, 310);
            this.gbPackageInfo.TabIndex = 2;
            this.gbPackageInfo.TabStop = false;
            this.gbPackageInfo.Text = "Package Information";
            // 
            // txtZip
            // 
            this.txtZip.Location = new System.Drawing.Point(527, 168);
            this.txtZip.Name = "txtZip";
            this.txtZip.Size = new System.Drawing.Size(100, 22);
            this.txtZip.TabIndex = 11;
            this.txtZip.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtZip_KeyPress);
            // 
            // cmbState
            // 
            this.cmbState.FormattingEnabled = true;
            this.cmbState.Location = new System.Drawing.Point(312, 172);
            this.cmbState.Name = "cmbState";
            this.cmbState.Size = new System.Drawing.Size(121, 24);
            this.cmbState.TabIndex = 10;
            this.cmbState.Text = "Lista de estados";
            // 
            // lblZip
            // 
            this.lblZip.AutoSize = true;
            this.lblZip.Location = new System.Drawing.Point(476, 174);
            this.lblZip.Name = "lblZip";
            this.lblZip.Size = new System.Drawing.Size(29, 16);
            this.lblZip.TabIndex = 8;
            this.lblZip.Text = "Zip:";
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.Location = new System.Drawing.Point(253, 174);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(41, 16);
            this.lblState.TabIndex = 6;
            this.lblState.Text = "State:";
            // 
            // txtCity
            // 
            this.txtCity.Location = new System.Drawing.Point(104, 174);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(100, 22);
            this.txtCity.TabIndex = 5;
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Location = new System.Drawing.Point(16, 177);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(32, 16);
            this.lblCity.TabIndex = 4;
            this.lblCity.Text = "City:";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(104, 88);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(560, 22);
            this.txtAddress.TabIndex = 3;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(16, 88);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(61, 16);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "Address:";
            // 
            // txtPackageID
            // 
            this.txtPackageID.Location = new System.Drawing.Point(104, 33);
            this.txtPackageID.Name = "txtPackageID";
            this.txtPackageID.Size = new System.Drawing.Size(560, 22);
            this.txtPackageID.TabIndex = 1;
            // 
            // lblPackageID
            // 
            this.lblPackageID.AutoSize = true;
            this.lblPackageID.Location = new System.Drawing.Point(16, 33);
            this.lblPackageID.Name = "lblPackageID";
            this.lblPackageID.Size = new System.Drawing.Size(81, 16);
            this.lblPackageID.TabIndex = 0;
            this.lblPackageID.Text = "Package ID:";
            // 
            // gbPackagesByState
            // 
            this.gbPackagesByState.Controls.Add(this.lstPackages);
            this.gbPackagesByState.Controls.Add(this.cmbFilterState);
            this.gbPackagesByState.Location = new System.Drawing.Point(771, 128);
            this.gbPackagesByState.Name = "gbPackagesByState";
            this.gbPackagesByState.Size = new System.Drawing.Size(255, 310);
            this.gbPackagesByState.TabIndex = 3;
            this.gbPackagesByState.TabStop = false;
            this.gbPackagesByState.Text = "Packages by State";
            // 
            // cmbFilterState
            // 
            this.cmbFilterState.FormattingEnabled = true;
            this.cmbFilterState.Location = new System.Drawing.Point(30, 33);
            this.cmbFilterState.Name = "cmbFilterState";
            this.cmbFilterState.Size = new System.Drawing.Size(203, 24);
            this.cmbFilterState.TabIndex = 12;
            this.cmbFilterState.SelectedIndexChanged += new System.EventHandler(this.cmbFilterState_SelectedIndexChanged);
            // 
            // lstPackages
            // 
            this.lstPackages.FormattingEnabled = true;
            this.lstPackages.ItemHeight = 16;
            this.lstPackages.Location = new System.Drawing.Point(30, 76);
            this.lstPackages.Name = "lstPackages";
            this.lstPackages.Size = new System.Drawing.Size(203, 212);
            this.lstPackages.TabIndex = 13;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(43, 455);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(109, 40);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "<BACK";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(396, 455);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(109, 40);
            this.btnRemove.TabIndex = 7;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(521, 455);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(109, 40);
            this.btnEdit.TabIndex = 8;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(636, 455);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(110, 40);
            this.btnNext.TabIndex = 9;
            this.btnNext.Text = "NEXT>";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(281, 455);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(109, 40);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnScanNew
            // 
            this.btnScanNew.Location = new System.Drawing.Point(158, 455);
            this.btnScanNew.Name = "btnScanNew";
            this.btnScanNew.Size = new System.Drawing.Size(109, 40);
            this.btnScanNew.TabIndex = 11;
            this.btnScanNew.Text = "Scan New";
            this.btnScanNew.UseVisualStyleBackColor = true;
            this.btnScanNew.Click += new System.EventHandler(this.btnScanNew_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1038, 524);
            this.Controls.Add(this.btnScanNew);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.gbPackagesByState);
            this.Controls.Add(this.gbPackageInfo);
            this.Controls.Add(this.txtArrivedAt);
            this.Controls.Add(this.lblArrivedAt);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbPackageInfo.ResumeLayout(false);
            this.gbPackageInfo.PerformLayout();
            this.gbPackagesByState.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblArrivedAt;
        private System.Windows.Forms.TextBox txtArrivedAt;
        private System.Windows.Forms.GroupBox gbPackageInfo;
        private System.Windows.Forms.Label lblPackageID;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtPackageID;
        private System.Windows.Forms.Label lblZip;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtZip;
        private System.Windows.Forms.ComboBox cmbState;
        private System.Windows.Forms.GroupBox gbPackagesByState;
        private System.Windows.Forms.ListBox lstPackages;
        private System.Windows.Forms.ComboBox cmbFilterState;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnScanNew;
    }
}

