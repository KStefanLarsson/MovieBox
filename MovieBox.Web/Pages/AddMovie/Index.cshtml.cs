using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieBox.Core.Interfaces.Services;
using MovieBox.Core.Models;

namespace MovieBox.Web.Pages.AddMovie
{
    public class IndexModel : PageModel
    {
        private readonly IMovieDetailsService _movieDetailsService;
        private readonly IDirectorsService _directorsService;
        private readonly IStarsService _starsService;

        public IndexModel(IMovieDetailsService movieDetailsService, IDirectorsService directorsService,
            IStarsService starsService)
        {
            _movieDetailsService = movieDetailsService;
            _directorsService = directorsService;
            _starsService = starsService;
        }

        public List<MovieDetail> Movies { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        //[BindProperty]
        //public int NumberOfCopies { get; set; }

        [BindProperty]
        public Director NewDirector { get; set; }

        [BindProperty]
        public MovieDetail NewMovie { get; set; }

        [BindProperty]
        public Star NewStar { get; set; }

        [BindProperty]
        public MovieCopy AddMovie { get; set; }
        public SelectList Directors { get; set; }

        public void FillDirectors()
        {
            var director = new List<SelectListItem>();
            foreach (var directors in _directorsService.GetAll())
            {
                director.Add(new SelectListItem { Text = directors.Name, Value = directors.Id.ToString() });
            }
            Directors = new SelectList(director, "Value", "Text");
        }
        public void OnGet()
        {
            Movies = _movieDetailsService.GetAll();
            FillDirectors();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Movies = _movieDetailsService.GetAll();
                FillDirectors();
                return Page();
            }

            var existingTitle = _movieDetailsService.GetByTitle(NewMovie.Title);
            if (existingTitle != null)
            {
                ModelState.AddModelError("NewMovie.Title", "The Title Already exist!");
                Movies = _movieDetailsService.GetAll();
                FillDirectors();
                return Page();
            }

            if (NewDirector.Name != null)
            {
                var existingDirector = _directorsService.GetByName(NewDirector.Name);
                if (existingDirector != null)
                {
                    ModelState.AddModelError("NewDirector.Name", "The Director Already exist!");
                    Movies = _movieDetailsService.GetAll();
                    FillDirectors();
                    return Page();
                }
                _directorsService.Add(NewDirector);
                _directorsService.Save();
                NewMovie.DirectorId = NewDirector.Id;
            }

            if (NewStar.Name != null)
            {
                var existingStar = _starsService.GetByName(NewStar.Name);
                if (existingStar != null)
                {
                    ModelState.AddModelError("NewStar.Name", "The Actor/Actress Already exist!");
                    Movies = _movieDetailsService.GetAll();
                    return Page();
                }
                _starsService.Add(NewStar);
                _starsService.Save();
                NewMovie.StarId = NewStar.Id;
            }

            _movieDetailsService.Add(NewMovie);
            _movieDetailsService.Save();
            Movies = _movieDetailsService.GetAll();
            FillDirectors();
            return Redirect("/Movies/Index");
        }
    }
}
