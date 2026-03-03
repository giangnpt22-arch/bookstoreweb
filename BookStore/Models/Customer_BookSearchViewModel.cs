using System.Collections.Generic;
using BookStore.Models;

namespace BookStore.ViewModels
{
    public class Customer_BookSearchViewModel
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public decimal? PriceMin { get; set; }
        public decimal? PriceMax { get; set; }
        public int? Year { get; set; }

        public string CoverImage { get; set; }

        public List<Book> Results { get; set; } = new List<Book>();

        public List<BookCategory> BookCategories { get; set; } = new List<BookCategory>();

    }
}
