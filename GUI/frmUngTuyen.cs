using System;
using System.Linq;
using System.Windows.Forms;
using UngTuyen.BLL;
using UngTuyen.DTO;

namespace UngTuyen
{
    public partial class frmUngTuyen : Form
    {
        readonly CandidateService service = new CandidateService();

        public frmUngTuyen() { InitializeComponent(); }

        Candidate Current
        {
            get { return dgv.CurrentRow == null ? null : dgv.CurrentRow.DataBoundItem as Candidate; }
        }

        private void frmUngTuyen_Load(object sender, EventArgs e)
        {
            clbSkill.Items.AddRange(service.GetSkills().ToArray());
            LoadCandidates();
        }

        void LoadCandidates()
        {
            dgv.DataSource = service.GetAll();
            ShowCurrent();
        }

        void ShowCurrent()
        {
            var c = Current;
            txtName.Text = c == null ? "" : c.FullName;
            txtEmail.Text = c == null ? "" : c.EmailAddress;
            txtExp.Text = c == null ? "" : c.WorkExperienceYear.ToString();
            txtSalary.Text = c == null ? "" : string.Format("{0:0.##}", c.ExpectedSalary);

            var ids = c == null ? null : service.GetSkillIds(c.CVNo);
            for (int i = 0; i < clbSkill.Items.Count; i++)
                clbSkill.SetItemChecked(i, ids != null && ids.Contains(((Skill)clbSkill.Items[i]).SkillNo));
        }

        private void dgv_SelectionChanged(object sender, EventArgs e) { ShowCurrent(); }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var c = Current;
            if (c == null) return;

            int exp = 0;
            decimal salary = 0;
            bool hasExp = txtExp.Text.Trim() != "", hasSalary = txtSalary.Text.Trim() != "";
            if ((hasExp && !int.TryParse(txtExp.Text, out exp)) ||
                (hasSalary && !decimal.TryParse(txtSalary.Text, out salary)))
            {
                MessageBox.Show("Kinh nghiệm và lương phải là số.");
                return;
            }

            try
            {
                service.Update(new Candidate
                {
                    CVNo = c.CVNo,
                    FullName = txtName.Text.Trim(),
                    EmailAddress = txtEmail.Text.Trim(),
                    WorkExperienceYear = hasExp ? exp : (int?)null,
                    ExpectedSalary = hasSalary ? salary : (decimal?)null
                }, clbSkill.CheckedItems.Cast<Skill>().Select(s => s.SkillNo).ToList());
                LoadCandidates();
                MessageBox.Show("Cập nhật thành công.");
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var c = Current;
            if (c == null || MessageBox.Show("Xóa ứng viên " + c.FullName + "?", "Xác nhận",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            service.Delete(c.CVNo);
            LoadCandidates();
        }

        private void mnuTim_Click(object sender, EventArgs e)
        {
            using (var f = new frmTimUngVien()) f.ShowDialog(this);
        }
    }
}
