using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using UngTuyen.BLL;
using UngTuyen.DTO;

namespace UngTuyen
{
    public partial class frmTimUngVien : Form
    {
        readonly JobService service = new JobService();

        public frmTimUngVien() { InitializeComponent(); }

        private void frmTimUngVien_Load(object sender, EventArgs e)
        {
            cboJob.DisplayMember = "JobTitle";
            cboJob.DataSource = service.GetAll();
            Search();
        }

        private void cboJob_SelectedIndexChanged(object sender, EventArgs e) { Search(); }

        void Search()
        {
            var job = cboJob.SelectedItem as Job;
            if (job == null) return;
            txtExp.Text = job.RequiredExperience.ToString();
            txtSalary.Text = job.RequiredMaxSalary.ToString("0.##");
            txtSkill.Text = job.SkillName;
            dgv.DataSource = service.FindCandidates(job);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var list = dgv.DataSource as List<Candidate>;
            if (list == null || list.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.");
                return;
            }
            using (var dlg = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "UngVienPhuHop.csv" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    service.ExportCsv(dlg.FileName, list);
                    MessageBox.Show("Xuất file thành công.");
                }
                catch (IOException ex) { MessageBox.Show("Không ghi được file: " + ex.Message); }
            }
        }
    }
}
