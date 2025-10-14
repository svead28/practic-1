using BookModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BookLogic
{
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new List<Book>();
        private int _nextId = 1;
        public InMemoryBookRepository()
        {
            _books.Add(new Book { Id = _nextId++, Title = "1984", Author = "Джордж Оруэлл", Year = 1949 });
            _books.Add(new Book { Id = _nextId++, Title = "Третья ловушка", Author = "Агата Кристи", Year = 1966 });
            _books.Add(new Book { Id = _nextId++, Title = "Второе нашествие марсиан", Author = "Стругацкие", Year = 1966 });
            _books.Add(new Book { Id = _nextId++, Title = "Блистающий мир", Author = "Александр Грин", Year = 1923 });
            _books.Add(new Book { Id = _nextId++, Title = "Слепящая тьма", Author = "Артур кестлер", Year = 1941 });
            _books.Add(new Book { Id = _nextId++, Title = "Смерть —дело одинокое", Author = "Рэй Брэдбери", Year = 1985 });
        }
        public IEnumerable<Book> GetAll()
        {
            return _books.ToList();
        }

        public Book GetById(int id)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }

        public void Add(Book book)
        {
            book.Id = _nextId++;
            _books.Add(book);
        }

        public bool Remove(int id)
        {
            var book = GetById(id);
            if (book == null) return false;
            _books.Remove(book);
            return true;
        }

        public bool Update(Book book)
        {
            var existing = GetById(book.Id);
            if (existing == null) return false;
            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Year = book.Year;
            return true;
        }
    }
}
