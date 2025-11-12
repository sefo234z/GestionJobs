using ConexionBaseDeDatos.Dal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConexionBaseDeDatos
{
    public partial class Form1 : Form
    {
        DbConnect dbconnect = new DbConnect();
        DalJob daljob = new DalJob();

        public Form1()
        {
            InitializeComponent();
        }

        private void butConectar_Click(object sender, EventArgs e)
        {
           dbconnect.Open();
            labConnect.BackColor = Color.Green;
            labConnect.Text = "CONECTADO";
        }
        private void butDesconectar_Click(object sender, EventArgs e)
        {
            dbconnect.Close();
            labConnect.BackColor = Color.Red;
            labConnect.Text = "DESCONECTADO";
          
        }
        private void butInsertFormulario_Click(object sender, EventArgs e)
        {
            int id = 0;
            string title = txtTitle.Text;
            string sMinSalary = numMinSalary.Text;
            string sMaxSalary = numMaxSalary.Text;

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Por favor, ingrese un nombre.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                Job job = CrearNuevoTrabajador(id, title, sMinSalary, sMaxSalary);
                bool funciona = daljob.InsertarNuevoTrabajo(job);

                if (funciona)
                {
                    MessageBox.Show("INSERT COMPLETADO");
                }
                else
                {
                    MessageBox.Show("No se ha podido insertar " + title +
                        " en la base de datos", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        public Job CrearNuevoTrabajador(int id,string title, string sMinSalary, string sMaxSalary)
        {
            decimal? minSalary = null;
            decimal? maxSalary = null;

            // Validar Min Salary
            if (!string.IsNullOrWhiteSpace(sMinSalary))
            {
                minSalary = Convert.ToDecimal(numMinSalary.Text);
            }

            // Validar Max Salary
            if (!string.IsNullOrWhiteSpace(sMaxSalary))
            {
                maxSalary = Convert.ToDecimal(numMaxSalary.Text);
            }

            Job job = new Job(id,title, minSalary, maxSalary);
            return job;
        }
        private void butSelect_Click_1(object sender, EventArgs e)
        {
            List<Job> jobsList = daljob.SelectJobs();
            lisJobs.DataSource = jobsList;
        }
        private void lisJobs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lisJobs.SelectedItem != null)
            {
                Job jobSelected = (Job)lisJobs.SelectedItem;

                txtIdJob.Text = jobSelected.job_id.ToString();
                txtTitle.Text = jobSelected.job_title;
                numMaxSalary.Text = jobSelected.max_salary.ToString();
                numMinSalary.Text = jobSelected.min_salary.ToString();

            }
        }
        private void butModificar_Click(object sender, EventArgs e)
        {
            string sId = txtIdJob.Text.ToString();
            int id = Convert.ToInt32(txtIdJob.Text);
            string title = txtTitle.Text;
            string sMinSalary = numMinSalary.Text;
            string sMaxSalary = numMaxSalary.Text;

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Por favor, ingrese un nombre.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                Job job = CrearNuevoTrabajador(id, title, sMinSalary, sMaxSalary);
                bool funciona = daljob.ModificarTrabajador(job);

                if (funciona)
                {
                    MessageBox.Show("MODIFICACION COMPLETADA");
                }
                else
                {
                    MessageBox.Show("No se ha podido modificar " + title +
                        " en la base de datos", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void butDelete_Click(object sender, EventArgs e)
        {
            if (lisJobs.SelectedItem != null)
            {
                Job jobSelected = (Job)lisJobs.SelectedItem;

                DialogResult respuesta = MessageBox.Show("¿Estás seguro de que deseas eliminar a "+jobSelected.ToString()+" ?",
                                                         "Confirmar acción",
                                                         MessageBoxButtons.YesNo,
                                                         MessageBoxIcon.Question
                                                         );
                if (respuesta == DialogResult.Yes)
                {
                    bool funciona = daljob.EliminarTrabajador(jobSelected);

                    if (funciona)
                    {
                        MessageBox.Show("HA SIDO ELIMINADO CORRECTAMENTE");
                    }
                    else
                    {
                        MessageBox.Show("No se ha podido eliminar " + jobSelected.job_title +
                            " en la base de datos", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Operación cancelada por el usuario.");
                }
            }
        }
    }
    
}
