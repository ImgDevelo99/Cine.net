using System;
using System.Collections.Generic;

namespace EjercicioCine.Models
{
    public partial class Pelicula
    {
        public Pelicula()
        {
            Calificaciones = new HashSet<Calificacione>();
        }

        public int PeliculaId { get; set; }
        public string? Imagen { get; set; }
        public string? Titulo { get; set; }
        public string? Autor { get; set; }
        public string? Descripcion { get; set; }

        public virtual ICollection<Calificacione> Calificaciones { get; set; }
    }
}
