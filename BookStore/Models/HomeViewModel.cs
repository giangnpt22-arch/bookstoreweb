using System.Collections.Generic;
using BookStore.Models;

namespace BookStore.HomeViewModels
{
    public class HomeViewModel
    {
        public string Title { get; set; }
        public string CoverImage { get; set; }
        public string BookID { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Year { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
        public List<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
        public List<Banner> Banners { get; set; }
        public List<PromotionalContent> Promotions { get; set; }
    }

}