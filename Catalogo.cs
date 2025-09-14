using System;
using System.Collections.Generic;

namespace CatalogoRevistas
{
    /// <summary>
    /// Clase que representa el catálogo de revistas.
    /// Contiene la lista de títulos y los métodos para administrarlos.
    /// </summary>
    public class Catalogo
    {
        private List<string> revistas;

        public Catalogo()
        {
            revistas = new List<string>();
        }

        /// <summary>
        /// Agrega un título de revista al catálogo.
        /// </summary>
        /// <param name="titulo">Título de la revista</param>
        public void AgregarRevista(string titulo)
        {
            revistas.Add(titulo);
        }

        /// <summary>
        /// Obtiene la lista completa de revistas.
        /// </summary>
        public List<string> ObtenerRevistas()
        {
            return revistas;
        }

        /// <summary>
        /// Método recursivo para buscar un título dentro del catálogo.
        /// </summary>
        /// <param name="titulo">Título a buscar</param>
        /// <param name="indice">Índice actual de la búsqueda</param>
        /// <returns>true si se encuentra, false en caso contrario</returns>
        public bool BuscarRevista(string titulo, int indice = 0)
        {
            if (indice >= revistas.Count)
                return false;

            if (revistas[indice].Equals(titulo, StringComparison.OrdinalIgnoreCase))
                return true;

            return BuscarRevista(titulo, indice + 1);
        }
    }
}
