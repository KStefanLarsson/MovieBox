using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieBox.Core.Interfaces.Services;
using MovieBox.Core.Models;

namespace MovieBox.Web.Pages.MovieInfo
{
    public class IndexModel : PageModel
    {
        private readonly IMovieDetailsService _movieDetailsService;

        public IndexModel(IMovieDetailsService movieDetailsService)
        {
            _movieDetailsService = movieDetailsService;
        }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public MovieDetail Movie { get; set; }


        public void OnGet()
        {
            Movie = _movieDetailsService.Get(Id);
        }

        public void OnPost()
        {
            Movie = _movieDetailsService.Get(Id);

        }
    }
}
