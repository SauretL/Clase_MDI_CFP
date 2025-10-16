using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CursoMDI
{
    public partial class MenuDeUsuario : Form
    {
        public MenuDeUsuario()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btn_guardar_Click(object sender, EventArgs e)
        {
            lbl_datos.Text = txt_nombre.Text + " " + txt_apellido.Text + " vive en " + txt_direccion.Text;
            txt_nombre.Text = "";
            txt_apellido.Text = "";
            txt_direccion.Text = "";
        }
    }
}
