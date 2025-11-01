using Core.Entities;

namespace Core.Interfaces
{
    public interface IPersonRepo
    {
        public Task<bool> Exists(int id);
        public Task<Person> GetById(int id);
        public Task<Person> Create(Person person);
        public Task<Person> Update(Person person);
        public Task<Person> Delete(int id);
        public Task<Dictionary<int, Person>> GetAll();
        public Task SaveAll(Dictionary<int, Person> persons);
    }
}
