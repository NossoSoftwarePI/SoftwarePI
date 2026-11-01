using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // guna2TextBox1 = usuário | guna2TextBox2 = senha
        // guna2Button1  = fechar  | guna2Button2  = login

        public Form1()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string usuario = guna2TextBox1.Text.Trim();

            if (usuario.Length == 0)
            {
                MessageBox.Show("Informe o usuário para entrar.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                guna2TextBox1.Focus();
                return;
            }

            // TEMPORÁRIO: ainda não existe banco de usuários nem verificação de senha.
            // Por enquanto, o usuário "admin" entra como administrador (pode fixar notas)
            // e qualquer outro nome entra como colaborador.
            bool isAdmin = usuario.Equals("admin", StringComparison.OrdinalIgnoreCase);

            // Instancia e abre o Form2 (mural de notas)
            Form2 form2 = new Form2(usuario, isAdmin, this);
            form2.Show();

            // Esconde o Form1 (tela de login)
            this.Hide();
        }

        // Chamado pelo botão "Sair" do Form2 antes de mostrar o login de novo.
        public void LimparCampos()
        {
            guna2TextBox1.Text = string.Empty;
            guna2TextBox2.Text = string.Empty;
            guna2TextBox1.Focus();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
