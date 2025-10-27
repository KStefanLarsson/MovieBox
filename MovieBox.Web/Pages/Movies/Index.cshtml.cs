using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieBox.Core.Interfaces.Services;
using MovieBox.Core.Models;

namespace MovieBox.Web.Pages.Movies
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

        [BindProperty]
        public Genre Genre { get; set; } = Genre.Select;
        public List<MovieDetail> Movies { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Title { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Director { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string Star { get; set; } = "";


        public void OnGet()
        {
            //Movies = _movieDetailsService.GetAll();
            Movies = _movieDetailsService.GetAll()
            .Where(a => a.Title
            .Contains(Title, StringComparison.InvariantCultureIgnoreCase)).ToList();
        }

        public IActionResult OnPost()
        {
            _directorsService.GetAll();
            _starsService.GetAll();

            Movies = _movieDetailsService.GetAll();
            return RedirectToPage("/MovieInfo/Index");
        }
    }
}
