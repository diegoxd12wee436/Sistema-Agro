using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_agro
{
    public partial class recomendaciones : Form
    {
        public recomendaciones(string tip_cultivo)//literalmente lo mando sin necesidad de usar classe publica
        {
            InitializeComponent();
            label1.Text = $"Plan de cultivo para {tip_cultivo}";//agrega el cultivo arriba en el label
            //ahora los headers del dtg
            //dtg_rec.Columns.Add("Etapa", "Etapa de cultivo");
            //dtg_rec.Columns.Add("Tipo_Abono", "Tipo de abono");
            //dtg_rec.Columns.Add("frecuencia","Frecuencia recomendada");
            dtg_rec.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dtg_rec.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dtg_rec.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            rec_a_ver(tip_cultivo.ToLower()); //lo mando en minisculas por si las moscas
        }
        //aqui va el metodo para el dtg
        private void rec_a_ver( string cultivo)
        {
            List<Tips_por_cultivos> fila = new List<Tips_por_cultivos>();
            if(cultivo == "maiz")
            {
                //aqui cada objeto es una fila
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "Siembra",
                    tipo_Abono = "18-46-0 (fosfórico)",
                    frecuencia = "1 vez al fondo, al sembrar"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "15–20 días",
                    tipo_Abono = "Urea (nitrogenado)",
                    frecuencia = "1 vez (apartado del tronco para no quemarlo)"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "30–40 días",
                    tipo_Abono = "Foliar (micronutrientes)",
                    frecuencia = "Cada 15 días, si hay estrés"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "50+ días",
                    tipo_Abono = "No aplicar",
                    frecuencia = "Solo seguimiento y cosecha"
                });
            }
            //////////////////////
            /// sandia
            if (cultivo == "sandia")
            {
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "10 días",
                    tipo_Abono = "Triple 15",
                    frecuencia = "Cada 15 días "
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "30 días",
                    tipo_Abono = "Sulfato de potasio",
                    frecuencia = "Cada 10 días, en floración "
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "50 días",
                    tipo_Abono = "Foliar con calcio",
                    frecuencia = "Cada 7 días, si hay frutos"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "70+ días",
                    tipo_Abono = "No aplicar",
                    frecuencia = "Solo cosecha y limpieza"
                });
            }
            //////////////////////
            /// frijol
            if (cultivo == "frijoles")
            {
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "siembra",
                    tipo_Abono = "Fosfato diamónico",
                    frecuencia = "1 vez al surco"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "15 días",
                    tipo_Abono = "Urea o foliar",
                    frecuencia = "1 vez, si hay buen desarollo vegetativo"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "Floración",
                    tipo_Abono = "Foliar con boro",
                    frecuencia = "1 vez, si hay deficiencia"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "fructificacion",
                    tipo_Abono = "No aplicar",
                    frecuencia = "Solo riego y control"
                });
            }
            if (cultivo == "pina")
            {
                fila.Add(new Tips_por_cultivos
                {
                    etapa ="siembra",
                    tipo_Abono = " 18-46-0 (fosfórico)",
                    frecuencia = "1 vez al fondo, al sembrar"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "Crecimiento",
                    tipo_Abono = "Triple 15 / 12-24-12",
                    frecuencia = "Cada 30 días"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "Fructificación",
                    tipo_Abono = "Foliar con calcio/micros",
                    frecuencia = "1 vez al fondo, al sembrar"
                });
                fila.Add(new Tips_por_cultivos
                {
                    etapa = "Pre-cosecha",
                    tipo_Abono = "No aplicar",
                    frecuencia = "Solo seguimiento"
                });
            }
            dtg_rec.DataSource = fila;
        }

        private void recomendaciones_Load(object sender, EventArgs e)
        {
            this.CenterToParent();

        }

    }
}
