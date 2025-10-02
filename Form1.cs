using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_agro
{
    public partial class login_form : Form
    {
        public login_form()
        {
            InitializeComponent();
            this.CenterToParent();            
            //cambia imagen de fondo segun la hora
            int hora = DateTime.Now.Hour;
            if (hora > 6 && hora < 18)
            {
                pictureBox1.Image = Properties.Resources.agriculture_farm_land_countryside_aerial_view_green_3200x2000_3985;
            }
            else
            {
                pictureBox1.Image = Properties.Resources.countryside_night;
            }
        }

        private void Log_btn_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(user_log.Text) || string.IsNullOrEmpty(pass_log.Text))
            {
                MessageBox.Show("Porfavor introduzca su Usuario o Clave para continuar","Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                user_log.Focus();
                return;
            }
            string usuario = user_log.Text;
            string pas = pass_log.Text;
            //aqui es diferente con objetos lo que el profe nos enseno la ve pasada con los estudiantes ns como explicar 
            List<User> lista = gestion_User.Cargar(); // mi explicacion: crea una lista de usuarios y la inicia con los que ya estan en el txt
            bool encontrado = false;
            foreach (User u in lista) // lee el usaurio por lista osea lo que tiene un user pass y username en cada lista
            {
                if (u.Username == usuario && u.Pass == pas)//si el user son iguales que en la lista se accede ejemplo una lista tiene user diego| contra mora 
                {
                    encontrado = true;               
                    break;
                }
            }
            if (encontrado)//si fue encontrado lo cambia a true y este if funcionaria
            {
                MessageBox.Show($"Bienvenido {usuario} :)");//muestra el msgbox
                // aqui vamos a poner para abrir otro formulario ponganlo ustedes pls
                //linea para convertir el otro en principal form
                //por error de rendimiento                
                this.DialogResult = DialogResult.OK;                
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o Clave incorrecta, porfavor verifique","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                user_log.Clear();//eliminar lo que estaba 
                pass_log.Clear();
                user_log.Focus();//aqui lo pongo focus 
            }
        }

        //boton de ir al registro porque no tiene cuenta
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            panel_reg.Visible = true;
            foreach(Control ctrl in panel_reg.Controls)
            {
                ctrl.Visible = true;
            }
            //ahora oculatar el login
            panel_login.Visible = false;
            foreach (Control ctrl in panel_login.Controls)
            {
                ctrl.Visible = false;
            }
        }
        //este boton va al login si tiene cuenta
        private void ir_a_log_btn_Click(object sender, EventArgs e)
        {
            panel_reg.Visible = false;
            foreach(Control ctrl in panel_reg.Controls)
            {
                ctrl.Visible = false;
            }
            //ahora muestra el panel de login
            panel_login.Visible = true;
            foreach (Control ctrl in panel_login.Controls)
            {
                ctrl.Visible = true;
            }
        }

        private void Sign_up_btn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(User_reg.Text) && !string.IsNullOrEmpty(User_pass_reg.Text))
            {
                User u = new User()
                {
                    Username = User_reg.Text,
                    Pass = User_pass_reg.Text
                };
                gestion_User.Guardar(u);//por esto me daba error nunca lo guardaba ---------------------------------------------------------------
                MessageBox.Show("Registro Exitoso");
                //ocultar el register y ir al login
                panel_reg.Visible = false;
                foreach(Control cont in panel_reg.Controls)
                {
                    cont.Visible = true;
                }
                //ahora el login
                panel_login.Visible = true;
                foreach( Control ctrl in panel_login.Controls)
                {
                    ctrl.Visible = true;
                }
            }
            else
            {
                MessageBox.Show("Porfavor introduzca su Usuario o Clave para continuar","Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                User_reg.Focus();
            }
        }
    }
}
