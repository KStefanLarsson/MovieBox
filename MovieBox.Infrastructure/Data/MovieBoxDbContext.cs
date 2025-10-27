using Microsoft.EntityFrameworkCore;
using MovieBox.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieBox.Infrastructure.Data
{
    public class MovieBoxDbContext : DbContext
    {
        public DbSet<MovieDetail> MovieDetails { get; set; }
        //public DbSet<MovieCopy> MovieCopies { get; set; }
        public DbSet<Star> Stars { get; set; }
        public DbSet<Director> Directors { get; set; }

        public MovieBoxDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureMovieDetails(modelBuilder);
            ConfigureDirectors(modelBuilder);
            ConfigureStars(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }

        private static void ConfigureStars(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Star>().Property(a => a.Id).ValueGeneratedOnAdd();
        }

        private static void ConfigureDirectors(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Director>().Property(a => a.Id).ValueGeneratedOnAdd();
        }

        private static void ConfigureMovieDetails(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MovieDetail>().Property(a => a.Genre).HasDefaultValue(Genre.Select);
            modelBuilder.Entity<MovieDetail>().Property(a => a.Id).ValueGeneratedOnAdd();
        }
    }
}
