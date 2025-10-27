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
    public class DirectorsService : IDirectorsService
    {
        private readonly MovieBoxDbContext _context;
        public DirectorsService(MovieBoxDbContext context)
        {
            _context = context;
        }

        public List<Director> GetAll() => _context.Directors.ToList();

        public Director GetByName(string name) => _context.Directors
            .Where(a => a.Name == name).FirstOrDefault();

        public void Add(Director director) => _context.Directors.Add(director);
        public void Update(Director director) => _context.Directors.Update(director);
        public void Save() => _context.SaveChanges();

    }
}
