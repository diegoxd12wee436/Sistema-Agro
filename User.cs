using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Sistema_agro
{
    public class User
    {
        public string Username { get; set; }
        public string Pass { get; set; }
    }
    public class gestion_User
    {
        //LO GUARDA AHI
        public static string ruta = Application.StartupPath + "\\users.txt";
        //AHORA LOS GUARDA EN LO DE ARRIBA
        public static void Guardar(User u)
        {
            using(StreamWriter sw = new StreamWriter(ruta, true))
            {
                sw.WriteLine($"{u.Username}|{u.Pass}");
            }   
        }
        //AHORA LOS LEE los user
        public static List<User> Cargar()
        {
            List<User> lista = new List<User>();//creo una lista de usuarios vacia
            if (File.Exists(ruta))//si el archivo existe
            {
                foreach (var linea in File.ReadAllLines(ruta))//por cada linea del archivo
                {
                    var datos = linea.Split('|');//separo por |
                    if (datos.Length == 2) // verifica el user
                    {
                        lista.Add(new User
                        { Username = datos[0],
                          Pass = datos[1]
                        });
                    }
                }
            }

            return lista;
        }
    }
}
