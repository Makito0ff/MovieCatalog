using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieCatalog.Models
{
    public class Genre
    {
        public int GenreId { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Movie> Movies { get; set; }

        public Genre()
        {
            Movies = new HashSet<Movie>();
        }
    }
}
