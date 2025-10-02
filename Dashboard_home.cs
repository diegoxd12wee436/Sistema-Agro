using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_agro
{
    public partial class Dashboard_home : Form
    {
        Datos_dash dash = new Datos_dash();//intancia del dash
        private DataTable cultivostbl; //tabla para el datagriview
        public Dashboard_home()
        {
            InitializeComponent();
            this.CenterToParent();
            cbx_cantidadcultivos.DropDownStyle = ComboBoxStyle.DropDownList;

        }
        //el metodo para agregar cultivos
        private void agregar_cultivo_Click(object sender, EventArgs e)
        {           
            if (string.IsNullOrWhiteSpace(cbx_cultivos.Text) || string.IsNullOrWhiteSpace(Tipo_area.Text) || string.IsNullOrEmpty(cbx_cantidadcultivos.Text) || string.IsNullOrEmpty(espacio_txb.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string cultivo = cbx_cultivos.Text;
            string area = Tipo_area.Text;
            int cantidad_sembrada = int.Parse(cbx_cantidadcultivos.Text.Replace(",",""));
            int num_areas = int.Parse(espacio_txb.Text);
            DateTime fecha_siembra = DateTime.Now.Date;//el tiempo se toma auto 
            string Observaciones = Obs_txb.Text;
            string estado = estado_cult.Text;
            //llamar a la clase y darle los datos
            var nuevoCultivo = new Cultivo
            {
                Nombre_cultivo = cultivo,
                cant_sembrada = cantidad_sembrada,
                tipo_area = area,
                estado = estado,
                Area_sembrada = num_areas,
                Fecha_siembra = fecha_siembra,
                observation = Observaciones
            };
            //ahora los guardo
            //intancia
           
            dash.GuardarDatos(nuevoCultivo);//guardo los cultivos en el txt
            MessageBox.Show("Datos de cultivo guardados :) ", "Hecho", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ////ahora que se coloquen en el data gribwiew
            //==============================================
            //==============================================
            //==============================================
            //ahora la tabla del grib
            //actualiza el grib            
            var lista_cultivos = dash.cargar();
            cultivostbl.Clear();
            foreach (var cult in lista_cultivos)
            {
                cultivostbl.Rows.Add(
                    cult.Nombre_cultivo,
                    cult.cant_sembrada,
                    cult.tipo_area,
                    cult.estado,
                    cult.Area_sembrada,
                    cult.Fecha_siembra,
                    cult.observation
                    );
            }
            //muestra los datos
            dtg_datoss.DataSource = null;//refresca se me bugeaba y anadia otro repetido
            dtg_datoss.DataSource = cultivostbl;

        }

        private void Limpiar_btn_Click(object sender, EventArgs e)
        {
            cbx_cultivos.SelectedIndex = -1; //no muestra nada
            Tipo_area.StartIndex = 1;
            cbx_cantidadcultivos.Text = "";
            espacio_txb.Text = "";
            Obs_txb.Clear();
            cbx_cultivos.Focus();//lo dejasolo para escribir osea fijo 

        }

        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2ToggleSwitch1.Checked)
            {
                // 🌙 Fondo oscuro
                this.BackColor = ColorTranslator.FromHtml("#2C3639");
                //el panel 1 no lo puse se ve raro 
                guna2Panel2.FillColor = ColorTranslator.FromHtml("#3F4E4F");
                guna2Panel3.FillColor = ColorTranslator.FromHtml("#3F4E4F");                
                pictureBox2.Image = Properties.Resources.cloudy_night_2675857;
            }
            else
            {
                // ☀️ Fondo claro
                this.BackColor = Color.FromArgb(220, 208, 168);
                guna2Panel1.FillColor = Color.FromArgb(94, 147, 108);
                guna2Panel2.FillColor = Color.FromArgb(177, 171, 134);
                guna2Panel3.FillColor = Color.FromArgb(177, 171, 134);
                pictureBox2.Image = Properties.Resources.sun_5127050;
            }
        }
        //evento load del form
        private void Dashboard_home_Load(object sender, EventArgs e)
        {            
            cultivostbl = new DataTable();
            cultivostbl.Columns.Add("Cultivo");
            cultivostbl.Columns.Add("Cantidad", typeof(int));
            cultivostbl.Columns.Add("Tipo de Area");
            cultivostbl.Columns.Add("Estado");
            cultivostbl.Columns.Add("Numero de Areas",typeof(int));
            cultivostbl.Columns.Add("Fecha de Siembra",typeof(DateTime));
            cultivostbl.Columns.Add("Observaciones");
            dtg_datoss.DataSource = cultivostbl;
            //ahora cagar los datos a la tabla eso son los titulos a hora el cont
            
            dtg_datoss.AllowUserToAddRows = false; //se bugeo sin eso en mi cpmpu ns
            var lista_cultivos = dash.cargar();
            foreach (var cult in lista_cultivos)
            {
                cultivostbl.Rows.Add(
                    cult.Nombre_cultivo,
                    cult.cant_sembrada,
                    cult.tipo_area,
                    cult.estado,
                    cult.Area_sembrada,
                    cult.Fecha_siembra,
                    cult.observation
                    );
            }
            //muestra los datos
            //refresco
            dtg_datoss.Columns[6].Width = 200;
            dtg_datoss.DataSource = cultivostbl;



        }
        //boton eliminar
        private void guna2Button2_Click(object sender, EventArgs e)
        {
           int rowselected = dtg_datoss.CurrentCell.RowIndex;
            if (rowselected < 0)
            { 
                MessageBox.Show("Por favor seleccione una fila para eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (rowselected >= 0)
            {
                dash.eliminar(rowselected);
                //actualiza el grib            
                var lista_cultivos = dash.cargar();
                cultivostbl.Clear();
                foreach (var cult in lista_cultivos)
                {
                    cultivostbl.Rows.Add(
                        cult.Nombre_cultivo,
                        cult.cant_sembrada,
                        cult.tipo_area,
                        cult.estado,
                        cult.Area_sembrada,
                        cult.Fecha_siembra,
                        cult.observation
                        );
                }
                //muestra los datos
                dtg_datoss.DataSource = null;//refresca se me bugeaba y anadia otro repetido               
                dtg_datoss.DataSource = cultivostbl;
            }
        }
        //ahora editar datos del grib
        //cad ves que caambie algo ese evento lo capta
        private void dtg_datoss_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            int filaedit = e.RowIndex;
            if(filaedit >=0 )
            {
                var Cult_editado = new Cultivo
                {
                    Nombre_cultivo = dtg_datoss.Rows[filaedit].Cells[0].Value.ToString(),
                    cant_sembrada = int.Parse(dtg_datoss.Rows[filaedit].Cells[1].Value.ToString()),
                    tipo_area = dtg_datoss.Rows[filaedit].Cells[2].Value.ToString(),
                    estado= dtg_datoss.Rows[filaedit].Cells[3].Value.ToString(),
                    Area_sembrada = int.Parse(dtg_datoss.Rows[filaedit].Cells[4].Value.ToString()),
                    Fecha_siembra = DateTime.Parse(dtg_datoss.Rows[filaedit].Cells[5].Value.ToString()),
                    observation = dtg_datoss.Rows[filaedit].Cells[6].Value.ToString()
                };
                //lo edita en el txt
                dash.editar(filaedit, Cult_editado);//actualiza el grib abajp si esta linea no
                var lista_cultivos = dash.cargar();
                cultivostbl.Clear();
                foreach (var cult in lista_cultivos)
                {
                    cultivostbl.Rows.Add(
                        cult.Nombre_cultivo,
                        cult.cant_sembrada,
                        cult.tipo_area,
                        cult.estado,
                        cult.Area_sembrada,
                        cult.Fecha_siembra,
                        cult.observation
                        );
                }
                //muestra los datos
                dtg_datoss.DataSource = null;//refresca se me bugeaba y anadia otro repetido
                dtg_datoss.DataSource = cultivostbl;
            }
        }





        //poner cultivos en el combo box
        private void ActualizarCantidadCultivos()
            {
                MessageBox.Show($"Cultivo: '{cbx_cultivos.SelectedItem}', Área: '{Tipo_area.SelectedItem}'");
                if (string.IsNullOrWhiteSpace(cbx_cultivos.Text) || string.IsNullOrWhiteSpace(Tipo_area.Text))
                {
                    MessageBox.Show("Por favor, seleccione un cultivo y un tipo de área.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                
                string cultivo = cbx_cultivos.Text.Trim().ToLowerInvariant();
                string area = Tipo_area.Text.Trim().ToLowerInvariant();
                cbx_cantidadcultivos.Items.Clear();

                if (cultivo == "sandia" && area == "hectareas")
                {
                    object[] san_hec = new object[] { "4,000", "8,000", "12,000", "16,000", "20,000", "24,000" };
                    cbx_cantidadcultivos.Items.AddRange(san_hec);
                }
                else if (cultivo == "sandia" && area == "manzanas")
                {
                    object[] san_man = new object[] { "2,500", "5,000", "7,500", "10,000", "12,500", "15,000" };
                    cbx_cantidadcultivos.Items.AddRange(san_man);
                }
                else if (cultivo == "maiz" && area == "hectareas")
                {
                     object[] mai_hec = new object[] { "60,000", "120,000", "180,000", "240,000", "300,000", "360,000" };
                     cbx_cantidadcultivos.Items.AddRange(mai_hec);
                }
                else if (cultivo == "maiz" && area == "manzanas")
                {
                    object[] mai_man = new object[] { "30,000", "60,000", "90,000", "110,000", "140,000", "170,000" };
                    cbx_cantidadcultivos.Items.AddRange(mai_man);
                }
                else if(cultivo == "frijoles" && area == "manzanas")
                {
                     object[] fri_man = new object[] { "50,000", "100,000", "150,000", "200,000", "250,000", "300,000" };
                    cbx_cantidadcultivos.Items.AddRange(fri_man);
                }
                else if (cultivo == "frijoles" && area == "hectareas")
                {
                    object[] fri_hect = new object[] { "100,000", "200,000", "300,000", "400,000", "500,000", "600,000" };
                    cbx_cantidadcultivos.Items.AddRange(fri_hect);
                }
                else if (cultivo == "pina" && area =="manzanas")
                {
                    object[] pin_hect = new object[] { "31,000", "62,000", "93,000", "114,000", "145,000", "176,000" };
                    cbx_cantidadcultivos.Items.AddRange(pin_hect);
                }
                else if(cultivo =="pina" && area == "hectareas")
                {
                    object[] pina_man = new object[] { "62,000", "124,000", "186,000", "248,000", "310,000", "372,000" };
                    cbx_cantidadcultivos.Items.AddRange(pina_man);
                }           
                //ahora ve si hay itemas y lo pone en el primero el combobox
                if (cbx_cantidadcultivos.Items.Count > 0)
                {
                    cbx_cantidadcultivos.SelectedIndex = 0;
                }
            }

        //evento cambio de seleccion en el combo box para actulizar la cant de cultivos
        private void cbx_cultivos_SelectedIndexChanged(object sender, EventArgs e)
        {
           BeginInvoke((MethodInvoker)(() => ActualizarCantidadCultivos()));
            //aqui ese metodo dice caraga el actulizar cultivos hasta que se estbilicen los datos porque guna no renderiza bien los datos en un combo



        }

        private void Tipo_area_SelectedIndexChanged(object sender, EventArgs e)
        {
            BeginInvoke((MethodInvoker)(() => ActualizarCantidadCultivos()));



        }
        //voy a mandaar a crear otro form desde aqui
        private void dtg_datoss_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >=0)
            {
                int fila = e.RowIndex;
                string cultivo = dtg_datoss.Rows[fila].Cells["Cultivo"].Value?.ToString();
                recomendaciones rec = new recomendaciones(cultivo);
                rec.ShowDialog();

            }

        }
    }
}
