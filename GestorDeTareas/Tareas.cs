using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorDeTareas
{
    // La clase de dominio. Solo contiene datos y estado.
    public class Tarea
    {
        public int Id { get; private set; }
        public string Descripcion { get; private set; }
        public bool EstaCompleta { get; private set; }

        public Tarea(int id, string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                throw new ArgumentException("La descripción no puede estar vacía.");
            }

            Id = id;
            Descripcion = descripcion;
            EstaCompleta = false; // Una tarea siempre empieza como pendiente
        }

        // Método que modifica el estado interno del objeto
        public void Completar()
        {
            EstaCompleta = true;
        }
    }
}