using BookModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLogic
{
    public class BookLogic
    {
        private readonly IBookRepository _repo;

        public BookLogic(IBookRepository repo)
        {
            _repo = repo;
        }
        public void AddBook(Book book)
        {
            _repo.Add(book);
        }
        public bool RemoveBook(int id)
        {
            return _repo.Remove(id);
        }
        public bool UpdateBook(Book book)
        {
            return _repo.Update(book);
        }
        public IEnumerable<Book> GetAllBooks()
        {
            return _repo.GetAll();
        }
        public Book GetBookById(int id)
        {
            return _repo.GetById(id);
        }
        public IEnumerable<Book> GetBooksByAuthor(string author)
        {
            if (string.IsNullOrWhiteSpace(author))
                return new List<Book>();

            return _repo.GetAll()
                        .Where(b => b.Author.ToLower().Contains(author.ToLower()));
        }
        public IEnumerable<object> GetBooksGroupedByYear()
        {
            var allBooks = _repo.GetAll();
            var grouped = allBooks
                .GroupBy(b => b.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    Count = g.Count()
                });
            return grouped.ToList();
        }
    }
}
