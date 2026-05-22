using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Net.Http;

namespace PerrosApi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Evento del boton, se ejecuta al hacer clic en el boton "Mostrar perro"
        private async void btnPerro_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    //Cliente HTTP para consumir la API
                    using (HttpClient client = new HttpClient())
                    {
                        //Se obtiene la raza seleccionada
                        string raza = cmbRazas.SelectedItem.ToString();
                        string url;
                        
                        //Si selecciona random es un perro aleatorio 
                        if (raza == "random")
                        {
                            url = "https://dog.ceo/api/breeds/image/random";
                        }
                        else
                        {
                            //Si selecciona una raza, se construye la url con esa raza
                            url = $"https://dog.ceo/api/breed/{raza}/images/random";
                        }

                        //Se realiza la peticion HTTP a la API
                        var json = await client.GetStringAsync(url);

                        //Se conviente el JSON en un objeto C#
                        var data = JsonConvert.DeserializeObject<DogResponse>(json);

                        //Se carga la imagen usando el enlace recibido
                        pictureBox1.Load(data.message);
                    }
                }
                catch (Exception ex)
                {
                    //Si algo falla (No tener conexion a internet) 
                    MessageBox.Show("Error al cargar la imangen: " + ex.Message);
                }
            }
        }
        //Evento que se ejecuta al iniciar el formulario 
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbRazas.Items.Add("random");
            cmbRazas.Items.Add("husky");
            cmbRazas.Items.Add("bulldog");
            cmbRazas.Items.Add("labrador");
            cmbRazas.SelectedIndex = 0;
        }
    }
}
