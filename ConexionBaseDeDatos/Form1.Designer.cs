namespace ConexionBaseDeDatos
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.butConectar = new System.Windows.Forms.Button();
            this.butDesconectar = new System.Windows.Forms.Button();
            this.labConnect = new System.Windows.Forms.Label();
            this.butInsertFormulario = new System.Windows.Forms.Button();
            this.labFormulario = new System.Windows.Forms.Label();
            this.labJobTitle = new System.Windows.Forms.Label();
            this.labMinSalary = new System.Windows.Forms.Label();
            this.labMaxSalary = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.numMinSalary = new System.Windows.Forms.NumericUpDown();
            this.numMaxSalary = new System.Windows.Forms.NumericUpDown();
            this.labJob = new System.Windows.Forms.Label();
            this.lisJobs = new System.Windows.Forms.ListBox();
            this.butSelect = new System.Windows.Forms.Button();
            this.labJobId = new System.Windows.Forms.Label();
            this.txtIdJob = new System.Windows.Forms.TextBox();
            this.butModificar = new System.Windows.Forms.Button();
            this.butDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numMinSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxSalary)).BeginInit();
            this.SuspendLayout();
            // 
            // butConectar
            // 
            this.butConectar.Location = new System.Drawing.Point(59, 80);
            this.butConectar.Name = "butConectar";
            this.butConectar.Size = new System.Drawing.Size(145, 40);
            this.butConectar.TabIndex = 0;
            this.butConectar.Text = "Conectar";
            this.butConectar.UseVisualStyleBackColor = true;
            this.butConectar.Click += new System.EventHandler(this.butConectar_Click);
            // 
            // butDesconectar
            // 
            this.butDesconectar.Location = new System.Drawing.Point(297, 80);
            this.butDesconectar.Name = "butDesconectar";
            this.butDesconectar.Size = new System.Drawing.Size(143, 40);
            this.butDesconectar.TabIndex = 1;
            this.butDesconectar.Text = "Desconectar";
            this.butDesconectar.UseVisualStyleBackColor = true;
            this.butDesconectar.Click += new System.EventHandler(this.butDesconectar_Click);
            // 
            // labConnect
            // 
            this.labConnect.BackColor = System.Drawing.Color.Red;
            this.labConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labConnect.Location = new System.Drawing.Point(52, 19);
            this.labConnect.Name = "labConnect";
            this.labConnect.Size = new System.Drawing.Size(414, 45);
            this.labConnect.TabIndex = 2;
            this.labConnect.Text = "CLOSED";
            this.labConnect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // butInsertFormulario
            // 
            this.butInsertFormulario.Enabled = false;
            this.butInsertFormulario.Location = new System.Drawing.Point(37, 347);
            this.butInsertFormulario.Name = "butInsertFormulario";
            this.butInsertFormulario.Size = new System.Drawing.Size(131, 51);
            this.butInsertFormulario.TabIndex = 4;
            this.butInsertFormulario.Text = "Insert";
            this.butInsertFormulario.UseVisualStyleBackColor = true;
            this.butInsertFormulario.Click += new System.EventHandler(this.butInsertFormulario_Click);
            // 
            // labFormulario
            // 
            this.labFormulario.AutoSize = true;
            this.labFormulario.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labFormulario.Location = new System.Drawing.Point(12, 135);
            this.labFormulario.Name = "labFormulario";
            this.labFormulario.Size = new System.Drawing.Size(454, 29);
            this.labFormulario.TabIndex = 5;
            this.labFormulario.Text = "FORMULARIO NUEVO/MODIFICAR JOB";
            // 
            // labJobTitle
            // 
            this.labJobTitle.AutoSize = true;
            this.labJobTitle.Location = new System.Drawing.Point(56, 202);
            this.labJobTitle.Name = "labJobTitle";
            this.labJobTitle.Size = new System.Drawing.Size(33, 16);
            this.labJobTitle.TabIndex = 6;
            this.labJobTitle.Text = "Title";
            // 
            // labMinSalary
            // 
            this.labMinSalary.AutoSize = true;
            this.labMinSalary.Location = new System.Drawing.Point(56, 236);
            this.labMinSalary.Name = "labMinSalary";
            this.labMinSalary.Size = new System.Drawing.Size(73, 16);
            this.labMinSalary.TabIndex = 7;
            this.labMinSalary.Text = "Min. Salary";
            // 
            // labMaxSalary
            // 
            this.labMaxSalary.AutoSize = true;
            this.labMaxSalary.Location = new System.Drawing.Point(56, 284);
            this.labMaxSalary.Name = "labMaxSalary";
            this.labMaxSalary.Size = new System.Drawing.Size(77, 16);
            this.labMaxSalary.TabIndex = 8;
            this.labMaxSalary.Text = "Max. Salary";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(168, 202);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(152, 22);
            this.txtTitle.TabIndex = 9;
            // 
            // numMinSalary
            // 
            this.numMinSalary.Location = new System.Drawing.Point(168, 250);
            this.numMinSalary.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numMinSalary.Name = "numMinSalary";
            this.numMinSalary.Size = new System.Drawing.Size(152, 22);
            this.numMinSalary.TabIndex = 12;
            // 
            // numMaxSalary
            // 
            this.numMaxSalary.Location = new System.Drawing.Point(168, 292);
            this.numMaxSalary.Maximum = new decimal(new int[] {
            -727379968,
            232,
            0,
            0});
            this.numMaxSalary.Name = "numMaxSalary";
            this.numMaxSalary.Size = new System.Drawing.Size(152, 22);
            this.numMaxSalary.TabIndex = 13;
            // 
            // labJob
            // 
            this.labJob.AutoSize = true;
            this.labJob.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labJob.Location = new System.Drawing.Point(515, 135);
            this.labJob.Name = "labJob";
            this.labJob.Size = new System.Drawing.Size(295, 29);
            this.labJob.TabIndex = 14;
            this.labJob.Text = "MOSTRAR TODOS JOBS";
            // 
            // lisJobs
            // 
            this.lisJobs.FormattingEnabled = true;
            this.lisJobs.ItemHeight = 16;
            this.lisJobs.Location = new System.Drawing.Point(473, 182);
            this.lisJobs.Name = "lisJobs";
            this.lisJobs.Size = new System.Drawing.Size(411, 132);
            this.lisJobs.TabIndex = 15;
            this.lisJobs.SelectedIndexChanged += new System.EventHandler(this.lisJobs_SelectedIndexChanged);
            // 
            // butSelect
            // 
            this.butSelect.Location = new System.Drawing.Point(502, 350);
            this.butSelect.Name = "butSelect";
            this.butSelect.Size = new System.Drawing.Size(94, 50);
            this.butSelect.TabIndex = 16;
            this.butSelect.Text = "Refrescar";
            this.butSelect.UseVisualStyleBackColor = true;
            this.butSelect.Click += new System.EventHandler(this.butSelect_Click_1);
            // 
            // labJobId
            // 
            this.labJobId.AutoSize = true;
            this.labJobId.Location = new System.Drawing.Point(56, 170);
            this.labJobId.Name = "labJobId";
            this.labJobId.Size = new System.Drawing.Size(46, 16);
            this.labJobId.TabIndex = 17;
            this.labJobId.Text = "Job ID";
            // 
            // txtIdJob
            // 
            this.txtIdJob.Location = new System.Drawing.Point(168, 170);
            this.txtIdJob.Name = "txtIdJob";
            this.txtIdJob.ReadOnly = true;
            this.txtIdJob.Size = new System.Drawing.Size(152, 22);
            this.txtIdJob.TabIndex = 18;
            this.txtIdJob.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // butModificar
            // 
            this.butModificar.Location = new System.Drawing.Point(248, 347);
            this.butModificar.Name = "butModificar";
            this.butModificar.Size = new System.Drawing.Size(131, 53);
            this.butModificar.TabIndex = 19;
            this.butModificar.Text = "Modificar";
            this.butModificar.UseVisualStyleBackColor = true;
            this.butModificar.Click += new System.EventHandler(this.butModificar_Click);
            // 
            // butDelete
            // 
            this.butDelete.Location = new System.Drawing.Point(709, 350);
            this.butDelete.Name = "butDelete";
            this.butDelete.Size = new System.Drawing.Size(110, 53);
            this.butDelete.TabIndex = 20;
            this.butDelete.Text = "Eliminar";
            this.butDelete.UseVisualStyleBackColor = true;
            this.butDelete.Click += new System.EventHandler(this.butDelete_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 438);
            this.Controls.Add(this.butDelete);
            this.Controls.Add(this.butModificar);
            this.Controls.Add(this.txtIdJob);
            this.Controls.Add(this.labJobId);
            this.Controls.Add(this.butSelect);
            this.Controls.Add(this.lisJobs);
            this.Controls.Add(this.labJob);
            this.Controls.Add(this.numMaxSalary);
            this.Controls.Add(this.numMinSalary);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.labMaxSalary);
            this.Controls.Add(this.labMinSalary);
            this.Controls.Add(this.labJobTitle);
            this.Controls.Add(this.labFormulario);
            this.Controls.Add(this.butInsertFormulario);
            this.Controls.Add(this.labConnect);
            this.Controls.Add(this.butDesconectar);
            this.Controls.Add(this.butConectar);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GESTION JOBS";
            ((System.ComponentModel.ISupportInitialize)(this.numMinSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxSalary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butConectar;
        private System.Windows.Forms.Button butDesconectar;
        private System.Windows.Forms.Label labConnect;
        private System.Windows.Forms.Button butInsertFormulario;
        private System.Windows.Forms.Label labFormulario;
        private System.Windows.Forms.Label labJobTitle;
        private System.Windows.Forms.Label labMinSalary;
        private System.Windows.Forms.Label labMaxSalary;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.NumericUpDown numMinSalary;
        private System.Windows.Forms.NumericUpDown numMaxSalary;
        private System.Windows.Forms.Label labJob;
        private System.Windows.Forms.ListBox lisJobs;
        private System.Windows.Forms.Button butSelect;
        private System.Windows.Forms.Label labJobId;
        private System.Windows.Forms.TextBox txtIdJob;
        private System.Windows.Forms.Button butModificar;
        private System.Windows.Forms.Button butDelete;
    }
}

