using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using UngTuyen.DAL;
using UngTuyen.DTO;

namespace UngTuyen.BLL
{
    public class CandidateService
    {
        public List<Candidate> GetAll()
        {
            using (var uow = new UnitOfWork()) return uow.Candidates.GetAll();
        }

        public List<Skill> GetSkills()
        {
            using (var uow = new UnitOfWork()) return uow.Skills.GetAll();
        }

        public List<int> GetSkillIds(int cvNo)
        {
            using (var uow = new UnitOfWork()) return uow.Skills.GetIds(cvNo);
        }

        public void Update(Candidate c, IEnumerable<int> skillNos)
        {
            if (string.IsNullOrWhiteSpace(c.FullName) || string.IsNullOrWhiteSpace(c.EmailAddress))
                throw new ArgumentException("Họ tên và email không được trống.");
            if (c.WorkExperienceYear < 0 || c.ExpectedSalary < 0)
                throw new ArgumentException("Kinh nghiệm và lương không được âm.");
            try
            {
                using (var uow = new UnitOfWork())
                {
                    uow.Candidates.Update(c);
                    uow.Skills.Replace(c.CVNo, skillNos);
                    uow.Commit();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new ArgumentException("Email đã được ứng viên khác sử dụng.");
            }
        }

        public void Delete(int cvNo)
        {
            using (var uow = new UnitOfWork())
            {
                uow.Candidates.Delete(cvNo);
                uow.Commit();
            }
        }
    }

    public class JobService
    {
        public List<Job> GetAll()
        {
            using (var uow = new UnitOfWork()) return uow.Jobs.GetAll();
        }

        public List<Candidate> FindCandidates(Job job)
        {
            using (var uow = new UnitOfWork()) return uow.Candidates.FindMatching(job);
        }

        public void ExportCsv(string path, IEnumerable<Candidate> list)
        {
            Func<object, string> q = v => "\"" + Convert.ToString(v).Replace("\"", "\"\"") + "\"";
            var lines = new List<string> { "CVNo,Họ và tên,Email,Kinh nghiệm,Mức lương" };
            lines.AddRange(list.Select(c => string.Join(",", q(c.CVNo), q(c.FullName),
                q(c.EmailAddress), q(c.WorkExperienceYear), q(c.ExpectedSalary))));
            File.WriteAllLines(path, lines, new UTF8Encoding(true));
        }
    }
}
