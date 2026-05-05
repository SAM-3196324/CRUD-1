using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GUIA_7
{
    public partial class Form2 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        public Form2()
        {
            InitializeComponent();

            //USANDO LA CLASE DE CONEXION
            //CREO UN NUEVO OBJETO DE TIPO CONEXION Y LO ASIGNO A UN CN
            CONEXION cn = new CONEXION();

            //ACCESO A LA FUNCION CONEC DE LA CLASE CONEXION
            cn.conec();

            //AGREGO LA VARIABLE SCN A LA CADENA DE CONEXION
            sCn = cn.cadena;

            //CREO LA CONEXION PENSANDOLE COMO ARGUMENTO LA CADENA
            conn = new SqlConnection(sCn);

            //ABRO LA CONEXION
            conn.Open();
        }

        private void insertar2_Click(object sender, EventArgs e)
        {
            try
            {
                //CREO LA VARIABLE QUE CONTENDRA LA CONSULTA SQL DE INSERCION
                string inserparticipante;

                inserparticipante = "INSERT INTO PARTICIPANTES (CODIGO,NOMBRES,APELLIDOS,EDAD)";
                inserparticipante += "VALUES (@carnet, @nombre, @apellido, @edad)";

                insert1 = new SqlCommand(inserparticipante, conn);

                insert1.Parameters.Add(new SqlParameter("@carnet", SqlDbType.VarChar));
                insert1.Parameters["@carnet"].Value = txtcod2.Text;

                insert1.Parameters.Add(new SqlParameter("@nombre", SqlDbType.VarChar));
                insert1.Parameters["@nombre"].Value = txtnom2.Text;

                insert1.Parameters.Add(new SqlParameter("@apellido", SqlDbType.VarChar));
                insert1.Parameters["@apellido"].Value = txtapel2.Text;

                insert1.Parameters.Add(new SqlParameter("@edad", SqlDbType.Int));
                insert1.Parameters["@edad"].Value = txtedad2.Text;

                insert1.ExecuteNonQuery();

                //LIMPIAMOS LOS TEXTBOX
                txtcod2.Text = "";
                txtnom2.Text = "";
                txtapel2.Text = "";
                txtedad2.Text = "";

                MessageBox.Show("REGISTRO AGREGADO");
                conn.Close();
            }

            catch
            {
                MessageBox.Show("ERROR");
            }
        }

        private void btnbuscar2_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1(); //INSTANCIAMOS UN OBJETO DE TIPO

            formu1.Show(); //MOSTRAMOS EL FORM1

            this.Hide(); //OCULTAMOS EL FORM2
        }
    }
}
