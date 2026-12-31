using System.Collections.Generic;
using System.Data.SqlClient;
using UngTuyen.DTO;

namespace UngTuyen.DAL
{
    public interface ICandidateRepository
    {
        List<Candidate> GetAll();
        List<Candidate> FindMatching(Job job);
        void Update(Candidate c);
        void Delete(int cvNo);
    }

    public interface ISkillRepository
    {
        List<Skill> GetAll();
        List<int> GetIds(int cvNo);
        void Replace(int cvNo, IEnumerable<int> skillNos);
    }

    public interface IJobRepository { List<Job> GetAll(); }

    class CandidateRepository : ICandidateRepository
    {
        readonly UnitOfWork uow;
        public CandidateRepository(UnitOfWork uow) { this.uow = uow; }

        static Candidate Map(SqlDataReader r)
        {
            return new Candidate
            {
                CVNo = (int)r["CVNo"],
                FullName = (string)r["FullName"],
                EmailAddress = (string)r["EmailAddress"],
                WorkExperienceYear = r["WorkExperienceYear"] as int?,
                ExpectedSalary = r["ExpectedSalary"] as decimal?
            };
        }

        public List<Candidate> GetAll()
        {
            return uow.Query("SELECT * FROM Candidate ORDER BY CVNo", Map);
        }

        public List<Candidate> FindMatching(Job job)
        {
            return uow.Query(
                @"SELECT c.* FROM Candidate c JOIN CandidateSkill cs ON cs.CVNo = c.CVNo
                  WHERE cs.SkillNo = @p0 AND c.WorkExperienceYear >= @p1 AND c.ExpectedSalary <= @p2",
                Map, job.RequiredSkillId, job.RequiredExperience, job.RequiredMaxSalary);
        }

        public void Update(Candidate c)
        {
            uow.Execute(
                @"UPDATE Candidate SET FullName=@p0, EmailAddress=@p1,
                  WorkExperienceYear=@p2, ExpectedSalary=@p3 WHERE CVNo=@p4",
                c.FullName, c.EmailAddress, c.WorkExperienceYear, c.ExpectedSalary, c.CVNo);
        }

        public void Delete(int cvNo)
        {
            uow.Execute("DELETE FROM Candidate WHERE CVNo=@p0", cvNo);
        }
    }

    class SkillRepository : ISkillRepository
    {
        readonly UnitOfWork uow;
        public SkillRepository(UnitOfWork uow) { this.uow = uow; }

        public List<Skill> GetAll()
        {
            return uow.Query("SELECT * FROM Skill ORDER BY SkillNo",
                r => new Skill { SkillNo = (int)r["SkillNo"], SkillName = (string)r["SkillName"] });
        }

        public List<int> GetIds(int cvNo)
        {
            return uow.Query("SELECT SkillNo FROM CandidateSkill WHERE CVNo=@p0",
                r => (int)r["SkillNo"], cvNo);
        }

        public void Replace(int cvNo, IEnumerable<int> skillNos)
        {
            uow.Execute("DELETE FROM CandidateSkill WHERE CVNo=@p0", cvNo);
            foreach (var no in skillNos)
                uow.Execute("INSERT INTO CandidateSkill (CVNo, SkillNo) VALUES (@p0, @p1)", cvNo, no);
        }
    }

    class JobRepository : IJobRepository
    {
        readonly UnitOfWork uow;
        public JobRepository(UnitOfWork uow) { this.uow = uow; }

        public List<Job> GetAll()
        {
            return uow.Query(
                "SELECT j.*, s.SkillName FROM Job j JOIN Skill s ON s.SkillNo = j.RequiredSkillId",
                r => new Job
                {
                    JobTitle = (string)r["JobTitle"],
                    RequiredSkillId = (int)r["RequiredSkillId"],
                    SkillName = (string)r["SkillName"],
                    RequiredExperience = (int)r["RequiredExperience"],
                    RequiredMaxSalary = (decimal)r["RequiredMaxSalary"]
                });
        }
    }
}
