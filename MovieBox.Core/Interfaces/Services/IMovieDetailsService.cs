using MovieBox.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBox.Core.Interfaces.Services
{
    public interface IMovieDetailsService
    {
        List<MovieDetail> GetAll();
        MovieDetail Get(int id);
        public MovieDetail GetByTitle(string Title);
        public void Add(MovieDetail movieDetials);
        public void Update(MovieDetail movieDetials);
        public void Save();

    }
}
