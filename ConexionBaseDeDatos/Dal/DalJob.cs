using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConexionBaseDeDatos.Dal
{
    public class DalJob
    {
        public bool InsertarNuevoTrabajo(jobs jobInsertar)
        {
            try
            {
                EmployeesDataContext dc = new EmployeesDataContext();
                dc.jobs.InsertOnSubmit(jobInsertar);
                dc.SubmitChanges();
                return true;           
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<jobs> SelectJobs()
        {
            EmployeesDataContext dc = new EmployeesDataContext();
            List <jobs> jobsList = (from job in dc.jobs
                                             select job).ToList();


            return jobsList;
        }
        public bool ModificarTrabajador(jobs jobModificar)
        {
            bool modificado = false;
            
            try
            {
                EmployeesDataContext dc = new EmployeesDataContext();

                jobs j = (from job in dc.jobs
                          where job.job_id == jobModificar.job_id
                          select job).FirstOrDefault();

                j.job_title = jobModificar.job_title;
                j.min_salary = jobModificar.min_salary;
                j.max_salary = jobModificar.max_salary;
                dc.SubmitChanges();
                modificado = true; 
            }
            catch (Exception)
            {
                modificado = false;
            }

            return modificado;
        }
        public bool EliminarTrabajador(jobs jobEliminar)
        {
            bool modificado = false;
            
            try
            {
                EmployeesDataContext dc = new EmployeesDataContext();

                jobs jobEliminado = (from job in dc.jobs
                          where job.job_id == jobEliminar.job_id
                          select job).FirstOrDefault();
                dc.jobs.DeleteOnSubmit(jobEliminado);
                dc.SubmitChanges();
                modificado = true;        
            }
            catch (Exception)
            {
                modificado = false;
            }
            return modificado;
        }
        public bool InsertarNuevoTrabajob(jobs job)
        {
            try
            {
                EmployeesDataContext dc = new EmployeesDataContext();

                dc.jobs.InsertOnSubmit(job);
                dc.SubmitChanges();
                return true;   
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
