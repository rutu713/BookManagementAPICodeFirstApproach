using BookManagementAPICodeFirstApproach.Repository;
using BookManagementAPICodeFirstApproach.Entity.Model;
using BookManagementAPICodeFirstApproach.Service.Defination;

namespace BookManagementAPICodeFirstApproach.Service.Implementation
{
    public class BookService: IBookService
    {
        private readonly IRepository<Book> _repository;
        public BookService(IRepository<Book> repository)
        {
            _repository = repository;
        }

        public Book Add(Book obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
                
            if (string.IsNullOrEmpty(obj.Title))
                throw new ArgumentException("Book title cannot be null or empty.");

            return _repository.Add(obj);
        }

        public bool Delete(int id)
        {
            var existing = _repository.GetById(id);

            if (existing != null)
                throw new Exception("Book not found");
            _repository.Delete(id);

            return true;
        }
        public List<Book> GetAll()
        {
            return _repository.GetAll();
        }

        public Book GetById(int id)
        {
            var Book= _repository.GetById(id);

            if (Book != null)
                throw new Exception("Book not found");
            return Book;
        }

        public Book Update(int id, Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));
            var existing = _repository.GetById(id);
            if (existing != null)
                throw new Exception("Book not found");
            book.Id = id;
            _repository.Update(book);
            return book;
        }
    }
}
