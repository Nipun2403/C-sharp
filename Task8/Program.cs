using System;
using System.Collections.Generic;
using System.Linq;

public interface IRepository<T>
{
    void Add(T item);
    List<T> GetAll();
    T GetById(int id);
    void Update(int id, T item);
    void Delete(int id);
}

public class Repository<T> : IRepository<T> where T : class
{
    private Dictionary<int, T> _storage = new Dictionary<int, T>();
    private int _currentId = 1;

    public void Add(T item)
    {
        _storage[_currentId++] = item;
    }

    public List<T> GetAll()
    {
        return _storage.Values.ToList();
    }

    public T GetById(int id)
    {
        return _storage.ContainsKey(id) ? _storage[id] : null;
    }

    public void Update(int id, T item)
    {
        if (_storage.ContainsKey(id))
        {
            _storage[id] = item;
        }
    }

    public void Delete(int id)
    {
        if (_storage.ContainsKey(id))
        {
            _storage.Remove(id);
        }
    }
}

public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        IRepository<Student> studentRepository = new Repository<Student>();

        // ADD
        studentRepository.Add(new Student { Name = "Ivan", Age = 26 });
        studentRepository.Add(new Student { Name = "Judy", Age = 27 });

        // GET ALL
        Console.WriteLine("All Students:");
        PrintAll(studentRepository);

        var student = studentRepository.GetById(1);
        Console.WriteLine($"\nStudent with ID 1: {student?.Name}");

        studentRepository.Update(1, new Student { Name = "Ivan Updated", Age = 28 });

        studentRepository.Delete(2);

        Console.WriteLine("\nAfter Update/Delete:");
        PrintAll(studentRepository);
    }

    static void PrintAll(IRepository<Student> repo)
    {
        int studentId = 1;
        foreach (var student in repo.GetAll())
        {
            Console.WriteLine($"ID: {studentId++}, Name: {student.Name}, Age: {student.Age}");
        }
    }
}