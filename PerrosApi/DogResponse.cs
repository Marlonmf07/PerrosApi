using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PerrosApi
{
    //Sirve para guardar la respuesta que devuelve la API
    public class DogResponse
    {
        //Aqui se guarda el link de la imagen del perro que devuelve la API
        public string message { get; set; }
        //Aqui se guarda si la respueta fue exitosa o no 
        public string status { get; set; }
    }
}
