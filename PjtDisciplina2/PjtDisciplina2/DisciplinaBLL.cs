using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PjtDisciplina2
{
    public class DisciplinaBLL
    {
        public static void conecta()
        {
            DisciplinaDAL.conecta();
        }

        public static void desconecta()
        {
            DisciplinaDAL.desconecta();
        }

        public static void validaCodigo(Disciplina umaDisciplina, char op)
        {
            Erro.setErro(false);
            if (umaDisciplina.getCodigo() <= 0)
            {
                Erro.setMsg("O código é de preenchimento obrigatório!");
                return;
            }
            if (op == 'c')
                DisciplinaDAL.consultaUmaDisciplina(umaDisciplina);
            else
                DisciplinaDAL.excluiUmaDisciplina(umaDisciplina);
        }

        public static void validaDados(Disciplina umaDisciplina, char op)
        {
            Erro.setErro(false);
            if (umaDisciplina.getCodigo() <= 0)
            {
                Erro.setMsg("O código é de preenchimento obrigatório!");
                return;
            }
            if (umaDisciplina.getDescricao().Equals(""))
            {
                Erro.setMsg("A descrição é de preenchimento obrigatório!");
                return;
            }
            if (umaDisciplina.getHoras() <= 0)
            {
                Erro.setMsg("As horas são de preenchimento obrigatório!");
                return;
            }

            if (op == 'i')
                DisciplinaDAL.inseriUmaDisciplina(umaDisciplina);
            else
                DisciplinaDAL.atualizaUmaDisciplina(umaDisciplina);

        }


    }
}
