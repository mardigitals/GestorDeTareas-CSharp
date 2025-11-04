using System;

namespace GestorDeTareas
{
    class Program
    {
        // Hacemos el gestor estático para que sea accesible desde todos los métodos auxiliares
        private static readonly GestorTareas _gestor = new GestorTareas();

        static void Main(string[] args)
        {
            Console.WriteLine("--- Gestor de Tareas Simplificado ---");

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\nMenú:");
                Console.WriteLine("1. Crear nueva tarea");
                Console.WriteLine("2. Completar tarea (por ID)");
                Console.WriteLine("3. Listar tareas PENDIENTES");
                Console.WriteLine("4. Listar tareas COMPLETAS");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AccionCrearTarea();
                        break;
                    case "2":
                        AccionCompletarTarea();
                        break;
                    case "3":
                        AccionListarPendientes();
                        break;
                    case "4":
                        AccionListarCompletas();
                        break;
                    case "5":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            }
            Console.WriteLine("¡Adiós!");
        }

        private static void AccionCrearTarea()
        {
            Console.Write("Ingrese la descripción de la tarea: ");
            string descripcion = Console.ReadLine();
            try
            {
                var tarea = _gestor.CrearTarea(descripcion);
                Console.WriteLine($"Tarea creada con ID: {tarea.Id}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private static void AccionCompletarTarea()
        {
            Console.Write("Ingrese el ID de la tarea a completar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                if (_gestor.CompletarTarea(id))
                {
                    Console.WriteLine("Tarea completada exitosamente.");
                }
                else
                {
                    Console.WriteLine("Error: Tarea no encontrada o ya estaba completa.");
                }
            }
            else
            {
                Console.WriteLine("ID no válido.");
            }
        }

        private static void AccionListarPendientes()
        {
            Console.WriteLine("\n--- Tareas Pendientes ---");
            var pendientes = _gestor.ObtenerTareasPendientes();
            if (pendientes.Count == 0)
            {
                Console.WriteLine("(No hay tareas pendientes)");
            }
            foreach (var tarea in pendientes)
            {
                Console.WriteLine($" [ID: {tarea.Id}] {tarea.Descripcion}");
            }
        }

        private static void AccionListarCompletas()
        {
            Console.WriteLine("\n--- Tareas Completas ---");
            var completas = _gestor.ObtenerTareasCompletas();
            if (completas.Count == 0)
            {
                Console.WriteLine("(No hay tareas completas)");
            }
            foreach (var tarea in completas)
            {
                Console.WriteLine($" [ID: {tarea.Id}] {tarea.Descripcion}");
            }
        }
    }
}