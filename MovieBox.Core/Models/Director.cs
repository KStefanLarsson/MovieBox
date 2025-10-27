using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBox.Core.Models
{
    public class Director
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<MovieDetail> Movies { get; set; }

    }
}
