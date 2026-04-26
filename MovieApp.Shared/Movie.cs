using System;
using System.Collections.Generic;
using System.Text;

namespace MovieApp.Shared
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Rating { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
