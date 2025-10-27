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
    public class StarsService : IStarsService
    {
        private readonly MovieBoxDbContext _context;
        public StarsService(MovieBoxDbContext context)
        {
            _context = context;
        }

        public List<Star> GetAll() => _context.Stars.ToList();

        public Star GetByName(string name) => _context.Stars
            .Where(a => a.Name == name).FirstOrDefault();

        public void Add(Star stars) => _context.Stars.Add(stars);
        public void Update(Star stars) => _context.Stars.Update(stars);
        public void Save() => _context.SaveChanges();

    }
}
