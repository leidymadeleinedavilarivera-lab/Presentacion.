using System;
using System.Collections.Generic;
using System.Text;

namespace Dominio
{
    // Atributos: _id, _nombre, _descripcion, _activa

    public class Categoria
    {
        //Definir Atributos
        private int _id;
        private string _nombre;
        private string _descripcion;
        private bool _activa;

        // Definir propiedades
        //Get = Retornar o acceder al valor
        //Set = Asignar un valor a la propiedad

      
        //Propiedades publicas
        public int Id { get => _id; set => _id = value; }
        public string Nombre { get => _nombre; set => _nombre = value; }
        public string Descripcion { get => _descripcion; set => _descripcion = value; }
        public bool Activa { get => _activa; set => _activa = value; }
    }
}
