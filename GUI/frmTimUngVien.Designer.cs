namespace UngTuyen
{
    partial class frmTimUngVien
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
            this.label1 = new System.Windows.Forms.Label();
            this.cboJob = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtExp = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSkill = new System.Windows.Forms.TextBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.btnExport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // label1
            this.label1.Name = "label1";
            this.label1.Location = new System.Drawing.Point(20, 23);
            this.label1.Size = new System.Drawing.Size(145, 23);
            this.label1.Text = "Vị trí ứng tuyển";
            // cboJob
            this.cboJob.Name = "cboJob";
            this.cboJob.Location = new System.Drawing.Point(170, 20);
            this.cboJob.Size = new System.Drawing.Size(450, 21);
            this.cboJob.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboJob.SelectedIndexChanged += new System.EventHandler(this.cboJob_SelectedIndexChanged);
            // label2
            this.label2.Name = "label2";
            this.label2.Location = new System.Drawing.Point(20, 63);
            this.label2.Size = new System.Drawing.Size(145, 23);
            this.label2.Text = "Kinh nghiệm ít nhất";
            // txtExp
            this.txtExp.Name = "txtExp";
            this.txtExp.Location = new System.Drawing.Point(170, 60);
            this.txtExp.Size = new System.Drawing.Size(450, 20);
            this.txtExp.ReadOnly = true;
            // label3
            this.label3.Name = "label3";
            this.label3.Location = new System.Drawing.Point(20, 98);
            this.label3.Size = new System.Drawing.Size(145, 23);
            this.label3.Text = "Mức lương tối đa";
            // txtSalary
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Location = new System.Drawing.Point(170, 95);
            this.txtSalary.Size = new System.Drawing.Size(450, 20);
            this.txtSalary.ReadOnly = true;
            // label4
            this.label4.Name = "label4";
            this.label4.Location = new System.Drawing.Point(20, 133);
            this.label4.Size = new System.Drawing.Size(145, 23);
            this.label4.Text = "Skill";
            // txtSkill
            this.txtSkill.Name = "txtSkill";
            this.txtSkill.Location = new System.Drawing.Point(170, 130);
            this.txtSkill.Size = new System.Drawing.Size(450, 20);
            this.txtSkill.ReadOnly = true;
            // dgv
            this.dgv.Name = "dgv";
            this.dgv.Location = new System.Drawing.Point(20, 175);
            this.dgv.Size = new System.Drawing.Size(600, 270);
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // btnExport
            this.btnExport.Name = "btnExport";
            this.btnExport.Location = new System.Drawing.Point(520, 455);
            this.btnExport.Size = new System.Drawing.Size(100, 32);
            this.btnExport.Text = "Export";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // frmTimUngVien
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 500);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboJob);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtExp);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtSalary);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtSkill);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.btnExport);
            this.Name = "frmTimUngVien";
            this.Text = "Tìm ứng viên";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.frmTimUngVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboJob;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtExp;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSkill;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Button btnExport;
    }
}
