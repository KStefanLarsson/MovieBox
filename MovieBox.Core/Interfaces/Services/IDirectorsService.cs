using MovieBox.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBox.Core.Interfaces.Services
{
    public interface IDirectorsService
    {
        Director GetByName(string name);
        List<Director> GetAll();
        public void Add(Director director);
        public void Update(Director director);
        public void Save();
    }
}
