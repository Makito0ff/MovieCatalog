using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieCatalog.DTOs
{
    public class MovieItemDto
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public double Rating { get; set; }
        public string GenreName { get; set; }
        public string DirectorName { get; set; }
        public string Description { get; set; }
    }
}
