using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.OleDb;
using System.Data;
using System.Windows.Forms;

namespace PjtDisciplina2
{

    public class DisciplinaDAL
    {
        private static String strConexao = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=BDLivros.mdb";
        private static OleDbConnection conn = new OleDbConnection(strConexao);
        private static OleDbCommand strSQL;
        private static OleDbDataReader result;
        private static OleDbDataAdapter adaptador;
        private static DataTable dt = new DataTable();
        private static int i = -1;
        private static Disciplina umaDisciplina = new Disciplina();

        public static void conecta()
        {
            try
            {
                conn.Open();
            }
            catch (Exception)
            {
                Erro.setMsg("Problemas ao se conectar ao Banco de Dados");
            }

        }

        public static void desconecta()
        {
            conn.Close();
        }

        public static void inseriUmaDisciplina(Disciplina umaDisciplina)
        {
            String aux = "insert into TabDisciplinas(Codigo,Descricao,Horas) values (@Codigo,@Descricao,@Horas)";
            conecta();
            strSQL = new OleDbCommand(aux, conn);
            strSQL.Parameters.Add("@Codigo", OleDbType.Integer).Value = umaDisciplina.getCodigo();
            strSQL.Parameters.Add("@Descricao", OleDbType.VarChar).Value = umaDisciplina.getDescricao();
            strSQL.Parameters.Add("@Horas", OleDbType.Integer).Value = umaDisciplina.getHoras();
            Erro.setErro(false);
            try
            {
                strSQL.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Erro.setMsg(ex.Message);
            }
            desconecta();
        }

        public static void excluiUmaDisciplina(Disciplina umaDisciplina)
        {
            String aux = "delete from TabDisciplinas where codigo = @Codigo";
            conecta();
            strSQL = new OleDbCommand(aux, conn);
            strSQL.Parameters.Add("@Codigo", OleDbType.Integer).Value = umaDisciplina.getCodigo();
            strSQL.ExecuteNonQuery();
            desconecta();
        }
        public static void atualizaUmaDisciplina(Disciplina umaDisciplina)
        {

            String aux = "update TabDisciplinas set Codigo=@Codigo, Descricao=@Descricao, Horas=@Horas where Codigo=@Codigo";
            conecta();
            strSQL = new OleDbCommand(aux, conn);
            strSQL.Parameters.Add("@Codigo", OleDbType.Integer).Value = umaDisciplina.getCodigo();
            strSQL.Parameters.Add("@Descricao", OleDbType.VarChar).Value = umaDisciplina.getDescricao();
            strSQL.Parameters.Add("@Horas", OleDbType.Integer).Value = umaDisciplina.getHoras();
            strSQL.ExecuteNonQuery();
            desconecta();
        }

        public static void consultaUmaDisciplina(Disciplina umaDisciplina)
        {
            String aux = "select * from TabDisciplinas where Codigo=@Codigo";
            conecta();
            strSQL = new OleDbCommand(aux, conn);
            strSQL.Parameters.Add("@Codigo", OleDbType.Integer).Value = umaDisciplina.getCodigo();
            result = strSQL.ExecuteReader();
            Erro.setErro(false);
            if (result.Read())
            {
                umaDisciplina.setCodigo(result.GetInt32(0));
                umaDisciplina.setDescricao(result.GetString(1));
                umaDisciplina.setHoras(result.GetInt32(2));
            }
            else
                Erro.setMsg("Disciplina não cadastrada.");
            desconecta();
        }
        public static int debugQtd()
        {
            return dt.Rows.Count;
        }
        public static void populaDR()
        {
            String sql = "select * from TabDisciplinas";

            conecta();

            adaptador = new OleDbDataAdapter(sql, conn);
            dt = new DataTable();
            adaptador.Fill(dt);
            adaptador.Dispose();

            desconecta();
        }
        private static void setDisciplina()
        {
            umaDisciplina.setCodigo(Convert.ToInt32(dt.Rows[i][0]));
            umaDisciplina.setDescricao(dt.Rows[i][1].ToString());
            umaDisciplina.setHoras(Convert.ToInt32(dt.Rows[i][2]));

        }

        public static Disciplina getProximo()
        {
            if (i < dt.Rows.Count - 1)
                i++;
            setDisciplina();
            return umaDisciplina;
        }

        public static Disciplina getAnterior()
        {
            if (i > 0)
                i--;
            setDisciplina();
            return umaDisciplina;
        }

        public static Disciplina getPrimeiro()
        {
            i = 0;
            setDisciplina();
            return umaDisciplina;
        }

        public static Disciplina getUltimo()
        {
            i = dt.Rows.Count - 1;
            setDisciplina();
            return umaDisciplina;
        }

    }
}
