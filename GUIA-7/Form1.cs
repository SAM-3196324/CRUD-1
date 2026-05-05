using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.OleDb;

namespace GUIA_7
{
    public partial class Form1 : Form
    {
        //DEFINO UA VARIABLE DE TIPO CONECTION
        private SqlConnection conn1;

        //DEFINO UNA VARIABLE DE TIPO DATAPTER
        private SqlDataAdapter da1;

        //DEFINO UNA VARIABLE DE TIPO DATAREADER
        private SqlDataReader dr1;

        //DEFINE UNA VARIABLE DE CONTENDRA LA CADENA DE CONEXION
        private string sCn1;

        //INSTANCIO UN VARIABLE OleDBConetion
        OleDbConnection cnn = new OleDbConnection();
        public Form1()
        {
            InitializeComponent();

            //LINEA DE CONEXION CON EL SERVIDOR DE BASE DE DATOS SQL POR OLEDB
            cnn.ConnectionString =
            @"PROVIDER=SQLOLEDB; Server=SAM\SQLEXPRESS;Database=BD_3196324;Uid=sa;pwd=123456";

            //OCULTAMOS EL BOTON DE MODIFICAR
            modificar1.Visible = false;

            //CONEXION POR MEDIO DE SQLCLIENT
            CONEXION cn1 = new CONEXION();
            cn1.conec();
            sCn1 = cn1.cadena;
            conn1 = new SqlConnection(sCn1);
            conn1.Open();
        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            txtedad1.Visible = true;
            txtnom1.Visible = true;
            txtapel1.Visible = true;
            modificar1.Visible = true;

            //VARIABLE QUE TENDRA LA CONSULTA
            string seleccion;

            seleccion = "SELECT * FROM PARTICIPANTES WHERE CODIGO = '" + txtcod1.Text + "'";
            da1 = new SqlDataAdapter(seleccion, conn1);

            SqlParameter prm = new SqlParameter("CODIGO", SqlDbType.VarChar);
            prm.Value = txtcod1.Text;

            da1.SelectCommand.Parameters.Add(prm); dr1 = da1.SelectCommand.ExecuteReader();
            while (dr1.Read())
            {
                txtnom1.Text = dr1["NOMBRES"].ToString().Trim();
                txtapel1.Text = dr1["APELLIDOS"].ToString().Trim();
                txtedad1.Text = dr1["EDAD"].ToString().Trim();
            }

            if (dr1 != null)
            {
                MessageBox.Show("DATOS ENCONTRADOS");
                dr1.Close();
            }
        }

        private void modificar1_Click(object sender, EventArgs e)
        {
            string actualizar;
            actualizar = "UPDATE PARTICIPANTES SET";

            actualizar += "NOMBRES = '" + txtnom1.Text + "' , APELLIDOS= '" + txtapel1.Text;
            actualizar += "'EDAD =" + txtedad1.Text + "WHERE CODIGO= '" + txtcod1 + "'";

            OleDbCommand datos = new OleDbCommand(actualizar, cnn);
            cnn.Open();

            //MANDANDO SQL A BASE DE DATOS
            datos.ExecuteNonQuery();
            cnn.Close();

            MessageBox.Show("REGISTRO ACTUALIZADO");
            Reset();
        }

        private void Reset()
        {
            txtcod1.Text = "";
            txtnom1.Text = "";
            txtapel1.Text = "";
            txtedad1.Text = "";

            txtedad1.Visible = false;
            txtnom1.Visible = false;
            txtapel1.Visible = false;
            modificar1.Visible = false;

            Form2 formu2 = new Form2();

            //MOSTRAMOS EL FORM2
            formu2.Show();

            //OCULTAMOS EL FORM1
            this.Hide();
        }
    }
}
