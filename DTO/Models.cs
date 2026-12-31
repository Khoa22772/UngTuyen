using System.ComponentModel;

namespace UngTuyen.DTO
{
    public class Candidate
    {
        public int CVNo { get; set; }
        [DisplayName("Họ và tên")] public string FullName { get; set; }
        [DisplayName("Email")] public string EmailAddress { get; set; }
        [DisplayName("Kinh nghiệm")] public int? WorkExperienceYear { get; set; }
        [DisplayName("Mức lương")] public decimal? ExpectedSalary { get; set; }
    }

    public class Skill
    {
        public int SkillNo { get; set; }
        public string SkillName { get; set; }
        public override string ToString() { return SkillName; }
    }

    public class Job
    {
        public string JobTitle { get; set; }
        public int RequiredSkillId { get; set; }
        public string SkillName { get; set; }
        public int RequiredExperience { get; set; }
        public decimal RequiredMaxSalary { get; set; }
    }
}
