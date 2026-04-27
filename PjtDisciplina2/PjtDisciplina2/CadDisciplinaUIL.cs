using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PjtDisciplina2
{
    public partial class CadDisciplinaUIL : Form
    {
        Disciplina umaDisciplina = new Disciplina();
        public CadDisciplinaUIL()
        {
            InitializeComponent();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                umaDisciplina.setCodigo(int.Parse(textBox1.Text));
                umaDisciplina.setDescricao(textBox2.Text);
                umaDisciplina.setHoras(int.Parse(textBox3.Text));
            }
            catch (Exception)
            {
                MessageBox.Show("Código e Horas devem ser numéricos válidos!");
                return;
            }

            DisciplinaBLL.validaDados(umaDisciplina, 'i');

            if (Erro.getErro())
                MessageBox.Show(Erro.getMsg());
            else
                MessageBox.Show("Dados inseridos com sucesso!");
        }


        private void CadDisciplinaUIL_Load(object sender, EventArgs e)
        {
            DisciplinaDAL.conecta();
            if (Erro.getErro())
            {
                MessageBox.Show("Banco de Dados não localizado - contate o suporte");
                Application.Exit();
            }
            else
            {
                DisciplinaDAL.populaDR();
            }
        }


        private void btnLer_Click(object sender, EventArgs e)
        {
            //erro
            try
            {
                umaDisciplina.setCodigo(int.Parse(textBox1.Text));
            }
            catch (Exception)
            {
                MessageBox.Show("Digite o código da Disciplina!");
                return;
            }
            DisciplinaBLL.validaCodigo(umaDisciplina, 'c');

            if (Erro.getErro())
                MessageBox.Show(Erro.getMsg());
            else
            {
                textBox1.Text = umaDisciplina.getCodigo().ToString();
                textBox2.Text = umaDisciplina.getDescricao();
                textBox3.Text = umaDisciplina.getHoras().ToString();

            }
        }

        private void CadDisciplinaUIL_FormClosing(object sender, FormClosingEventArgs e)
        {
            DisciplinaBLL.desconecta();
        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            try
            {
                umaDisciplina.setCodigo(int.Parse(textBox1.Text));
            }
            catch (Exception)
            {
                MessageBox.Show("Digite o código da Disciplina!");
                return;
            }

            DisciplinaBLL.validaCodigo(umaDisciplina, 'e');

            if (Erro.getErro())
                MessageBox.Show(Erro.getMsg());
            else
                MessageBox.Show("Disciplina Excluído!");
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            umaDisciplina.setCodigo(int.Parse(textBox1.Text));
            umaDisciplina.setDescricao(textBox2.Text);
            umaDisciplina.setHoras(int.Parse(textBox3.Text));


            DisciplinaBLL.validaDados(umaDisciplina, 'a');

            if (Erro.getErro())
                MessageBox.Show(Erro.getMsg());
            else
                MessageBox.Show("Dados alterados com sucesso!");
        }
        private void mostra()
        {
            textBox1.Text = umaDisciplina.getCodigo().ToString();
            textBox2.Text = umaDisciplina.getDescricao();
            textBox3.Text = umaDisciplina.getHoras().ToString();
        }

        private void btnPrimeiro_Click(object sender, EventArgs e)
        {
            umaDisciplina = DisciplinaDAL.getPrimeiro();
            mostra();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            umaDisciplina = DisciplinaDAL.getAnterior();
            mostra();
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            umaDisciplina = DisciplinaDAL.getProximo();
            mostra();
        }

        private void btnUltimo_Click(object sender, EventArgs e)
        {
            umaDisciplina = DisciplinaDAL.getUltimo();
            mostra();
        }
    }

}
