using System;
using System.Drawing;
using System.Windows.Forms;

namespace NominaApp
{
    public partial class Form1 : Form
    {
        private RadioButton radGerente, radTecnico;
        private Button btnCalcular;

        public Form1()
        {
            this.Text = "Sistema de Nómina (Polimorfismo)";
            this.Size = new Size(300, 200);

            radGerente = new RadioButton { Text = "Gerente", Location = new Point(20, 20), AutoSize = true };
            radTecnico = new RadioButton { Text = "Técnico", Location = new Point(20, 50), AutoSize = true };

            btnCalcular = new Button { Text = "Calcular Salario", Location = new Point(20, 90), Size = new Size(150, 30) };

            btnCalcular.Click += BtnCalcular_Click;

            this.Controls.AddRange(new Control[] { radGerente, radTecnico, btnCalcular });
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            
            Empleado emp;

            if (radGerente.Checked) emp = new Gerente();
            else if (radTecnico.Checked) emp = new Tecnico();
            else { MessageBox.Show("Seleccione un puesto"); return; }

            
            MessageBox.Show("El salario es: $" + emp.CalcularSalario());
        }
    }
}