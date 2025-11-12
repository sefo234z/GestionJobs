using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConexionBaseDeDatos
{
    public class Job
    {
        public int job_id { get; set; }
        public string job_title { get; set; }
        public decimal? min_salary { get; set; }
        public decimal? max_salary { get; set; }

        public Job() { }

        public Job(int Job_id, string Job_title, decimal? Min_salary, decimal? Max_salary)
        {
            job_id = Job_id;
            job_title = Job_title;
            min_salary = Min_salary;
            max_salary = Max_salary;
        }
        public Job(string Job_title, decimal? Min_salary, decimal? Max_salary)
        {
            job_title = Job_title;
            min_salary = Min_salary;
            max_salary = Max_salary;
        }
        public override string ToString()
        {
            return $"{job_id} - {job_title} (${min_salary} - ${max_salary})";
        }
    }
}
