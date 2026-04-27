using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PjtDisciplina2
{
    public class Disciplina
    {
        public int Codigo;
        public string Descricao;
        public int Horas;

        public void setCodigo(int _Codigo) { Codigo = _Codigo; }
        public void setDescricao(String _Descricao) { Descricao = _Descricao; }
        public void setHoras(int _Horas) { Horas = _Horas; }
      
        public int getCodigo() { return Codigo; }
        public String getDescricao() { return Descricao; }
        public int getHoras() { return Horas; }
     
    }
}