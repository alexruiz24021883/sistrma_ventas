using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using CapaNegocio;
using CapaEntidad;

namespace CapaPresentacion
{
    public partial class Login : Form

    {

        private int intentosFallidos = 0;
        public Login()
        {
            InitializeComponent();
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btningresar_Click(object sender, EventArgs e)
        {

            Usuario ousuario = new CN_Usuario().Listar().Where(u => u.Documento == txtdocumento.Text && u.Clave == txtclave.Text).FirstOrDefault();


            if (string.IsNullOrWhiteSpace(txtdocumento.Text) || string.IsNullOrWhiteSpace(txtclave.Text))
            {
                MessageBox.Show("Por favor, ingrese su documento y su clave para continuar.", "Campos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            //  validacion 3 intentos fallidos 
            if (ousuario == null)
            {
                intentosFallidos++;
                if (intentosFallidos >= 3)
                {
                    MessageBox.Show("Has superado el límite de 3 intentos fallidos. El sistema se cerrará.", "Bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show("No se encontró el usuario. Intento " + intentosFallidos + " de 3.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                return; 
            }

            // Validación de usuario inactivo
           
            if (ousuario.Estado == false)
            {
                MessageBox.Show("El usuario está inactivo. No tiene permisos para acceder al sistema.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

          
            intentosFallidos = 0;

            Inicio form = new Inicio(ousuario);
            form.Show();
            this.Hide();
            form.FormClosed += frm_closing;
        }

            

        

        private void frm_closing(object sender, FormClosedEventArgs e) {

            txtdocumento.Text = "";
            txtclave.Text = "";
            this.Show();
        }

        private void txtdocumento_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
