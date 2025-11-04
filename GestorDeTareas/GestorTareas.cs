using System;
using System.Collections.Generic;
using System.Linq;

namespace GestorDeTareas
{
    // La clase de servicio. Contiene la lógica de negocio.
    public class GestorTareas
    {
        private readonly List<Tarea> _tareas;
        private int _siguienteId;

        public GestorTareas()
        {
            _tareas = new List<Tarea>();
            _siguienteId = 1;
        }

        /// <summary>
        /// Crea una nueva tarea y la añade a la lista de pendientes.
        /// </summary>
        public Tarea CrearTarea(string descripcion)
        {
            var nuevaTarea = new Tarea(_siguienteId, descripcion);
            _siguienteId++;
            _tareas.Add(nuevaTarea);
            return nuevaTarea;
        }

        /// <summary>
        /// Marca una tarea como completa usando su ID.
        /// </summary>
        /// <returns>True si se completó, False si no se encontró o ya estaba completa.</returns>
        public bool CompletarTarea(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);

            if (tarea != null && !tarea.EstaCompleta)
            {
                tarea.Completar();
                return true;
            }

            // No se encontró la tarea o ya estaba completa
            return false;
        }

        /// <summary>
        /// Devuelve una lista de todas las tareas pendientes.
        /// </summary>
        public List<Tarea> ObtenerTareasPendientes()
        {
            return _tareas.Where(t => !t.EstaCompleta).ToList();
        }

        /// <summary>
        /// Devuelve una lista de todas las tareas completas.
        /// </summary>
        public List<Tarea> ObtenerTareasCompletas()
        {
            return _tareas.Where(t => t.EstaCompleta).ToList();
        }
    }
}