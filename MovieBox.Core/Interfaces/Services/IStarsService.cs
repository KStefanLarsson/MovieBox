using MovieBox.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBox.Core.Interfaces.Services
{
    public interface IStarsService
    {
        public Star GetByName(string name);
        public List<Star> GetAll();
        public void Add(Star stars);
        public void Update(Star stars);
        public void Save();
    }
}
