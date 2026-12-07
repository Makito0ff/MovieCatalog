using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieCatalog.Models
{
    public class Director
    {
        public int DirectorId { get; set; }
        public string FullName { get; set; }
        public virtual ICollection<Movie> Movies {  get; set; }

        public Director()
        {
            Movies = new HashSet<Movie>();
        }
    }
}
