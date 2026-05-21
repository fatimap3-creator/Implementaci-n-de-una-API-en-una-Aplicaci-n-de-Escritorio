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

namespace AppRecetasAPI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener comida ingresada
                string comida = txtComida.Text;
                if (comida == "")
                {
                    MessageBox.Show("Ingrese una comida");
                    return;
                }

                // URL API
                string url =
                    "https://www.themealdb.com/api/json/v1/1/search.php?s="
                    + comida;
                HttpClient cliente = new HttpClient();
                string respuesta = await cliente.GetStringAsync(url);
                MealResponse datos =
                    JsonConvert.DeserializeObject<MealResponse>(respuesta);
                if (datos.meals != null)
                {
                    Meal comidaEncontrada = datos.meals[0];
                    lblNombre.Text =
                        "Nombre: " + comidaEncontrada.strMeal;

                    lblCategoria.Text =
                        "Categoría: " + comidaEncontrada.strCategory;

                    lblPais.Text =
                        "País: " + comidaEncontrada.strArea;

                    rtbInstrucciones.Text =
                        comidaEncontrada.strInstructions;
                    picComida.Load(comidaEncontrada.strMealThumb);
                }
                else
                {
                    MessageBox.Show("Comida no encontrada");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
