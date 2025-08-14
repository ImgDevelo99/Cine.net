using System;
using System.Collections.Generic;

namespace EjercicioCine.Models
{
    public partial class Calificacione
    {
        public int CalificacionId { get; set; }
        public int? Pelicula { get; set; }
        public int? Estrellas { get; set; }

        public virtual Pelicula? PeliculaNavigation { get; set; }
    }
}
