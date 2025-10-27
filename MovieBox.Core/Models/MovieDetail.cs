using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBox.Core.Models
{
    public class MovieDetail
    {
        [NotMapped]
        public object Images { get; set; }
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Genre Genre { get; set; }
        //public List<MovieCopy> Copies { get; set; }
        public Director Director { get; set; }
        public int DirectorId { get; set; }
        public Star Star { get; set; }
        public int StarId { get; set; }
        public string Production { get; set; }
        public int ReleaseDate { get; set; }
    }

    public enum Genre
    {
        Select,
        Horror,
        Comedy,
        Animated,
        Action,
        Adventure,
        Drama,
        Thriller

    }
}
