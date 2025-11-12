using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConexionBaseDeDatos.Dal
{
    public class DalJob
    {
        DbConnect DbConnect = new DbConnect();

        public bool InsertarNuevoTrabajo(Job job)
        {
            bool insertar;
            DbConnect.Open();

            try
            {
                string sql = @"
                    INSERT INTO jobs (job_title, min_salary, max_salary)
                    VALUES (@job_title, @min_salary, @max_salary)";

                using (SqlCommand cmd = new SqlCommand(sql, DbConnect.Dbconexion))
                {
                    cmd.Parameters.AddWithValue("@job_title", job.job_title);
                    cmd.Parameters.AddWithValue("@min_salary", (object)job.min_salary ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@max_salary", (object)job.max_salary ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                    insertar = true;
                }
            }
            catch (Exception)
            {
                insertar = false;
            }

            DbConnect.Close();
            return insertar;
        }

        public List<Job> SelectJobs()
        {
            List<Job> jobs = new List<Job>();

            string query = "SELECT * FROM JOBS";
            DbConnect.Open();

            using (SqlCommand command = new SqlCommand(query, DbConnect.Dbconexion))
            using (SqlDataReader records = command.ExecuteReader())
            {
                while (records.Read())
                {
                    // Obtenemos los índices de las columnas una sola vez
                    int jobIdIndex = records.GetOrdinal("job_id");
                    int jobTitleIndex = records.GetOrdinal("job_title");
                    int minSalaryIndex = records.GetOrdinal("min_salary");
                    int maxSalaryIndex = records.GetOrdinal("max_salary");

                    // Leemos los valores con control de nulos
                    int jobId = records.GetInt32(jobIdIndex);
                    string jobName = records.GetString(jobTitleIndex);
                    decimal? minSalary = records.IsDBNull(minSalaryIndex)
                        ? (decimal?)null
                        : records.GetDecimal(minSalaryIndex);
                    decimal? maxSalary = records.IsDBNull(maxSalaryIndex)
                        ? (decimal?)null
                        : records.GetDecimal(maxSalaryIndex);

                    // Construimos un objeto con los valores leídos
                    Job job = new Job(jobId, jobName, minSalary, maxSalary);
                    jobs.Add(job);
                }
            }

            DbConnect.Close();
            return jobs;
        }
    }
}
