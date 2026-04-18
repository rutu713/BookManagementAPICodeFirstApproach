using BookManagementAPICodeFirstApproach.Service.Defination;
using BookManagementAPICodeFirstApproach.Repository;
using BookManagementAPICodeFirstApproach.Entity.Model;

namespace BookManagementAPICodeFirstApproach.Service.Implementation
{
    public class AuthorService : IAuthorService
    {
        private readonly IRepository<Author> _repository;

        public AuthorService(IRepository<Author> repository)
        {
            _repository = repository;
        }

        public Author Add(Author obj)
        {
            if(obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }

            if(string.IsNullOrEmpty(obj.Name))
            {
                throw new ArgumentException("Author name cannot be null or empty.");
            }

            return _repository.Add(obj);

        }

        public bool Delete(int id)
        {
            var existing= _repository.GetById(id);

            if (existing != null)
                throw new Exception("Author not found");
            _repository.Delete(id);

            return true;
        }

        public List<Author> GetAll()
        {
            return _repository.GetAll();
        }

        public Author GetById(int id)
        {
            var author = _repository.GetById(id);

            if (author != null)
                throw new Exception("Author not found");
            return author;
        }

        public Author Update(int id, Author author)
        {
            if (author == null)
                throw new ArgumentNullException(nameof(author));
            var existing = _repository.GetById(id);

            if (existing == null)
                throw new Exception("customer not found");

            author.Id = id;

            _repository.Update(author);

            return author;
        }
    }
}
