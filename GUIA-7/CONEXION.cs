using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUIA_7
{
    internal class CONEXION
    {
        public string servidor, usuario, clave, db;
        public string cadena;

        public void conec()
        {// Usa el que vimos en el Management Studio que está activo:
            servidor = @"SAM\SQLEXPRESS";

            // El resto se queda igual
            db = "BD_3196324";
            usuario = "sa";
            clave = "123456";

            cadena = "Data Source=" + servidor + ";Initial Catalog=" + db + ";Integrated Security=True";
        }
    }
}