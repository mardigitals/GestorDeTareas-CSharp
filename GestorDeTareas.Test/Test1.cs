using Microsoft.VisualStudio.TestTools.UnitTesting;
using GestorDeTareas; // Importante: usar el namespace del otro proyecto

namespace GestorDeTareas.Tests
{
    [TestClass]
    public class GestorTareasTests
    {
        // Declaramos un gestor que se reiniciará para cada prueba
        private GestorTareas _gestor;

        [TestInitialize]
        public void Setup()
        {
            // Arrange (Global): Crear una instancia limpia antes de CADA prueba
            _gestor = new GestorTareas();
        }

        // --- PRUEBA 1 ---
        [TestMethod]
        public void CrearTarea_DeberiaAgregarlaALaListaDePendientes()
        {
            // Arrange
            string descripcion = "Probar la creación de tareas";

            // Act
            var tareaCreada = _gestor.CrearTarea(descripcion);
            var tareasPendientes = _gestor.ObtenerTareasPendientes();

            // Assert
            Assert.IsNotNull(tareaCreada);
            Assert.AreEqual(1, tareasPendientes.Count);
            Assert.AreEqual(descripcion, tareasPendientes[0].Descripcion);
            Assert.IsFalse(tareasPendientes[0].EstaCompleta);
        }

        // --- PRUEBA 2 ---
        [TestMethod]
        public void CompletarTarea_TareaExistente_DeberiaMoverlaACompletas()
        {
            // Arrange
            var tarea = _gestor.CrearTarea("Tarea para completar");
            int idTarea = tarea.Id;

            // Act
            bool resultado = _gestor.CompletarTarea(idTarea);

            // Assert
            var tareasPendientes = _gestor.ObtenerTareasPendientes();
            var tareasCompletas = _gestor.ObtenerTareasCompletas();

            Assert.IsTrue(resultado);
            Assert.AreEqual(0, tareasPendientes.Count);
            Assert.AreEqual(1, tareasCompletas.Count);
            Assert.IsTrue(tareasCompletas[0].EstaCompleta);
        }

        // --- PRUEBA 3 ---
        [TestMethod]
        public void CompletarTarea_TareaInexistente_DeberiaDevolverFalse()
        {
            // Arrange
            // No se crea ninguna tarea. El gestor está vacío.
            int idInexistente = 99;

            // Act
            bool resultado = _gestor.CompletarTarea(idInexistente);

            // Assert
            Assert.IsFalse(resultado);
            Assert.AreEqual(0, _gestor.ObtenerTareasPendientes().Count);
            Assert.AreEqual(0, _gestor.ObtenerTareasCompletas().Count);
        }

        // --- (Extra) PRUEBA 4 ---
        [TestMethod]
        public void CompletarTarea_TareaYaCompletada_DeberiaDevolverFalse()
        {
            // Arrange
            var tarea = _gestor.CrearTarea("Tarea para completar dos veces");
            _gestor.CompletarTarea(tarea.Id); // Se completa la primera vez

            // Act
            bool resultadoSegundaVez = _gestor.CompletarTarea(tarea.Id); // Se intenta completar de nuevo

            // Assert
            Assert.IsFalse(resultadoSegundaVez, "No debería permitir completar una tarea ya completa.");
            Assert.AreEqual(1, _gestor.ObtenerTareasCompletas().Count, "Solo debe haber una tarea completa.");
        }
    }
}