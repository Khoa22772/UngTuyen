namespace UngTuyen
{
    partial class frmUngTuyen
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTim = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtExp = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.clbSkill = new System.Windows.Forms.CheckedListBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // menuStrip1
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(960, 24);
            // mnuChucNang
            this.mnuChucNang.Name = "mnuChucNang";
            this.mnuChucNang.Text = "Chức năng";
            // mnuTim
            this.mnuTim.Name = "mnuTim";
            this.mnuTim.Text = "Tìm ứng viên phù hợp";
            this.mnuTim.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.mnuTim.Click += new System.EventHandler(this.mnuTim_Click);
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(0, 35);
            this.lblTitle.Size = new System.Drawing.Size(960, 35);
            this.lblTitle.Text = "Quản lý thông tin hồ sơ ứng viên";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.ForeColor = System.Drawing.Color.Blue;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            // label1
            this.label1.Name = "label1";
            this.label1.Location = new System.Drawing.Point(15, 103);
            this.label1.Size = new System.Drawing.Size(145, 23);
            this.label1.Text = "Họ tên ứng viên";
            // txtName
            this.txtName.Name = "txtName";
            this.txtName.Location = new System.Drawing.Point(165, 100);
            this.txtName.Size = new System.Drawing.Size(195, 20);
            // label2
            this.label2.Name = "label2";
            this.label2.Location = new System.Drawing.Point(15, 143);
            this.label2.Size = new System.Drawing.Size(145, 23);
            this.label2.Text = "Email";
            // txtEmail
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Location = new System.Drawing.Point(165, 140);
            this.txtEmail.Size = new System.Drawing.Size(195, 20);
            // label3
            this.label3.Name = "label3";
            this.label3.Location = new System.Drawing.Point(15, 183);
            this.label3.Size = new System.Drawing.Size(145, 23);
            this.label3.Text = "Số năm kinh nghiệm";
            // txtExp
            this.txtExp.Name = "txtExp";
            this.txtExp.Location = new System.Drawing.Point(165, 180);
            this.txtExp.Size = new System.Drawing.Size(195, 20);
            // label4
            this.label4.Name = "label4";
            this.label4.Location = new System.Drawing.Point(15, 223);
            this.label4.Size = new System.Drawing.Size(145, 23);
            this.label4.Text = "Mức lương mong muốn";
            // txtSalary
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Location = new System.Drawing.Point(165, 220);
            this.txtSalary.Size = new System.Drawing.Size(195, 20);
            // label5
            this.label5.Name = "label5";
            this.label5.Location = new System.Drawing.Point(15, 263);
            this.label5.Size = new System.Drawing.Size(145, 23);
            this.label5.Text = "Kỹ năng";
            // clbSkill
            this.clbSkill.Name = "clbSkill";
            this.clbSkill.Location = new System.Drawing.Point(165, 260);
            this.clbSkill.Size = new System.Drawing.Size(195, 184);
            this.clbSkill.CheckOnClick = true;
            // btnUpdate
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Location = new System.Drawing.Point(40, 460);
            this.btnUpdate.Size = new System.Drawing.Size(100, 32);
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // btnDelete
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Location = new System.Drawing.Point(160, 460);
            this.btnDelete.Size = new System.Drawing.Size(100, 32);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // dgv
            this.dgv.Name = "dgv";
            this.dgv.Location = new System.Drawing.Point(380, 90);
            this.dgv.Size = new System.Drawing.Size(565, 402);
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.MultiSelect = false;
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            this.menuStrip1.Items.Add(this.mnuChucNang);
            this.mnuChucNang.DropDownItems.Add(this.mnuTim);
            // frmUngTuyen
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 520);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtExp);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtSalary);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.clbSkill);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgv);
            this.Name = "frmUngTuyen";
            this.Text = "Ứng tuyển";
            this.MainMenuStrip = this.menuStrip1;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmUngTuyen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNang;
        private System.Windows.Forms.ToolStripMenuItem mnuTim;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtExp;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckedListBox clbSkill;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgv;
    }
}
