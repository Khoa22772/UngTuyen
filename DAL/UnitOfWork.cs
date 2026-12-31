using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace UngTuyen.DAL
{
    // Một kết nối và một transaction dùng chung cho các repository
    public class UnitOfWork : IDisposable
    {
        const string ConnStr =
            @"Server=.\SQLEXPRESS;Database=Candidates;Integrated Security=True;TrustServerCertificate=True";

        readonly SqlConnection conn = new SqlConnection(ConnStr);
        readonly SqlTransaction tran;

        public ICandidateRepository Candidates { get; private set; }
        public ISkillRepository Skills { get; private set; }
        public IJobRepository Jobs { get; private set; }

        public UnitOfWork()
        {
            conn.Open();
            tran = conn.BeginTransaction();
            Candidates = new CandidateRepository(this);
            Skills = new SkillRepository(this);
            Jobs = new JobRepository(this);
        }

        SqlCommand Command(string sql, object[] args)
        {
            var cmd = new SqlCommand(sql, conn, tran);
            // Tham số đặt theo thứ tự: @p0, @p1, ...
            for (int i = 0; i < args.Length; i++)
                cmd.Parameters.AddWithValue("@p" + i, args[i] ?? DBNull.Value);
            return cmd;
        }

        internal void Execute(string sql, params object[] args)
        {
            using (var cmd = Command(sql, args)) cmd.ExecuteNonQuery();
        }

        internal List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params object[] args)
        {
            var list = new List<T>();
            using (var cmd = Command(sql, args))
            using (var reader = cmd.ExecuteReader())
                while (reader.Read()) list.Add(map(reader));
            return list;
        }

        public void Commit() { tran.Commit(); }

        // Chưa Commit thì transaction tự hủy
        public void Dispose() { tran.Dispose(); conn.Dispose(); }
    }
}
