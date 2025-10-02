using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace Sistema_agro
{
    public class Cultivo
    {
        public string Nombre_cultivo { get; set; }
        public int cant_sembrada { get; set; }
        public string tipo_area { get; set; }  
        public string estado { get; set; }
        public int Area_sembrada { get; set; }
        
        public DateTime Fecha_siembra { get; set; }
        public string observation { get; set; }
    }
    public class Datos_dash
    {
        public static string ruta = Application.StartupPath + "\\Cultivos.txt";
        //guargar datos en txt
        public void GuardarDatos(Cultivo nuevoCultivo)
        {
            using (StreamWriter sw = new StreamWriter(ruta, true))
            {
                sw.WriteLine($"{nuevoCultivo.Nombre_cultivo},{nuevoCultivo.cant_sembrada},{nuevoCultivo.tipo_area},{nuevoCultivo.estado},{nuevoCultivo.Area_sembrada},{nuevoCultivo.Fecha_siembra.ToShortDateString()},{nuevoCultivo.observation}");
            }
        }
        //leer datos del txt
        public List<Cultivo> cargar()
        {
            var cultivos = new List<Cultivo>();//creas una lista de cultivos vaciaa
            if (File.Exists(ruta))
            {
                foreach ( var line in File.ReadAllLines(ruta))
                {
                    var datos = line.Split(',');//aqui me bugeo le puse ///divide 
                    if (datos.Length == 7)//si hay 6 datos 
                    {
                        cultivos.Add(new Cultivo
                        {
                            Nombre_cultivo = datos[0],
                            cant_sembrada = int.Parse(datos[1]),
                            tipo_area = datos[2],
                            estado = datos[3],
                            Area_sembrada = int.Parse(datos[4]),
                            Fecha_siembra = DateTime.Parse(datos[5]),
                            observation = datos[6]
                        });
                    }

                }
            }
            return cultivos;
        }
        //eliminar
        public void eliminar(int index_delgrib)
        {
            var lineas = File.ReadAllLines(ruta).ToList();//convierte en list <string
            if (index_delgrib >=0 && index_delgrib < lineas.Count)
            {
                lineas.RemoveAt(index_delgrib);//elimina la linea en el index oseA TODO lo que va dentro del cultivo
                File.WriteAllLines(ruta, lineas);//sobreescribe nada literal                                
            }
            else
            {
                MessageBox.Show("Error");
            }



        }
        //ahora editar
        public void editar(int index, Cultivo cultivo_editado)
        {
            var lineas = File.ReadAllLines(ruta).ToList();
            if (index >= 0 && index < lineas.Count)
            {
                lineas[index] =$"{cultivo_editado.Nombre_cultivo}," +
                    $"{cultivo_editado.cant_sembrada}," +
                    $"{cultivo_editado.tipo_area}," +
                    $"{cultivo_editado.estado}" +
                    $"{cultivo_editado.Area_sembrada}," +
                    $"{cultivo_editado.Fecha_siembra.ToShortDateString()}," +
                    $"{cultivo_editado.observation}";
                File.WriteAllLines(ruta, lineas);//sobre escribe lo nuevo que puso el user pa no crear otro cultivo
            }
            else
            {
                MessageBox.Show("Error al editar ");
            }
        }
        

        
    
    }
}
