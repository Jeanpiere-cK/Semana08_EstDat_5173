using Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class Form1 : Form
    {
        ColaPrioridad cp = new ColaPrioridad();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Persona p = new Persona();

            p.nombre = txtNombres.Text;
            p.apellidos = txtApellidos.Text;
            p.edad = int.Parse(txtEdad.Text);
            p.prioridad = PrioridadCheck.Checked;

            cp.Encolar(p);

            txtNombres.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();
            PrioridadCheck.Checked = false;
        }
        private void DesencolarBt_Click(object sender, EventArgs e)
        {
            Persona p = cp.Desencolar();
            if(p != null)
            {
                MessageBox.Show(p.ToString());
                //MessageBox.Show("Persona Desencolada : \n" + p );
            }
            else
            {
                MessageBox.Show("Cola Vacía");
            }
        }
    }
}
