using System;

namespace CatalogoRevistas
{
    /// <summary>
    /// Clase que gestiona el menú interactivo y la lógica principal del programa.
    /// </summary>
    public class Menu
    {
        private Catalogo catalogo;

        public Menu()
        {
            catalogo = new Catalogo();
            InicializarCatalogo();
        }

        /// <summary>
        /// Carga 10 títulos de revistas en el catálogo.
        /// </summary>
        private void InicializarCatalogo()
        {
            catalogo.AgregarRevista("National Geographic");
            catalogo.AgregarRevista("Scientific American");
            catalogo.AgregarRevista("Time");
            catalogo.AgregarRevista("Forbes");
            catalogo.AgregarRevista("Nature");
            catalogo.AgregarRevista("Discover");
            catalogo.AgregarRevista("Popular Science");
            catalogo.AgregarRevista("Economist");
            catalogo.AgregarRevista("Wired");
            catalogo.AgregarRevista("Smithsonian");
        }

        /// <summary>
        /// Método que muestra el menú al usuario y gestiona la interacción.
        /// </summary>
        public void MostrarMenu()
        {
            int opcion;
            do
            {
                Console.WriteLine("\n=== Catálogo de Revistas ===");
                Console.WriteLine("1. Buscar revista");
                Console.WriteLine("2. Mostrar catálogo");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Por favor ingrese un número válido.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        BuscarRevista();
                        break;
                    case 2:
                        MostrarCatalogo();
                        break;
                    case 3:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida, intente de nuevo.");
                        break;
                }

            } while (opcion != 3);
        }

        /// <summary>
        /// Permite al usuario ingresar un título para buscarlo en el catálogo.
        /// </summary>
        private void BuscarRevista()
        {
            Console.Write("\nIngrese el título de la revista a buscar: ");
            string titulo = Console.ReadLine() ?? string.Empty; // ✅ evita null

            if (string.IsNullOrWhiteSpace(titulo))
            {
                Console.WriteLine("No ingresó un título válido.");
                return;
            }

            bool encontrado = catalogo.BuscarRevista(titulo);

            if (encontrado)
                Console.WriteLine("Resultado: Encontrado ✅");
            else
                Console.WriteLine("Resultado: No encontrado ❌");
        }

        /// <summary>
        /// Muestra todos los títulos del catálogo.
        /// </summary>
        private void MostrarCatalogo()
        {
            Console.WriteLine("\n--- Catálogo de Revistas ---");
            foreach (var revista in catalogo.ObtenerRevistas())
            {
                Console.WriteLine("- " + revista);
            }
        }
    }
}
