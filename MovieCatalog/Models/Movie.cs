using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieCatalog.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public double Rating { get; set; }
        public string Description { get; set; }

        public int GenreId { get; set; }
        public virtual Genre Genre { get; set; }

        public int DirectorId { get; set; }
        public virtual Director Director { get; set; }
    }
}
