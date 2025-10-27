using Microsoft.EntityFrameworkCore;
using MovieBox.Core.Interfaces.Services;
using MovieBox.Core.Models;
using MovieBox.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBox.Infrastructure.Services
{
    public class MovieDetailsService : IMovieDetailsService
    {
        private readonly MovieBoxDbContext _context;

        public MovieDetailsService(MovieBoxDbContext context)
        {
            _context = context;
        }

        public MovieDetail Get(int id) => _context.MovieDetails
            .Include(a => a.Star)
            .Include(a => a.Director)
            .FirstOrDefault(a => a.Id == id);

        public List<MovieDetail> GetAll() => _context.MovieDetails
            .Include(x => x.Director)
            .Include(x => x.Star)
            .ToList();

        public MovieDetail GetByTitle(string Title) => _context.MovieDetails
            .Where(a => a.Title == Title).FirstOrDefault();

        public void Add(MovieDetail movieDetail) => _context.MovieDetails.Add(movieDetail);

        public void Update(MovieDetail movieDetail) => _context.MovieDetails.Update(movieDetail);

        public void Save() => _context.SaveChanges();


    }
}
