namespace CursoMDI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void opcionesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MenuDeUsuario formusuario = new MenuDeUsuario();
            formusuario.MdiParent = this;
            formusuario.Show();
        }
    }
}
