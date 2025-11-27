using StudentJsonTxt.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentJsonTxt.repo
{
    internal class StudentRepositoryTxt
    {
        private readonly string _filePath;
        public StudentRepositoryTxt(string filePath = "students.txt")
        {
            _filePath = filePath;
        }

        public void Save(List<Student> students)
        {
            var lines = new List<string>();
            foreach (var s in students)
            {
                lines.Add($"{s.Name};{s.Grade}");
            }
           
            File.WriteAllLines(_filePath, lines); // Презаписва целия файл
        }

        public List<Student> Load()
        {
            
                var list = new List<Student>();
                if (!File.Exists(_filePath))
                {
                    Console.WriteLine("No file found!");
                    return list;
                }

                var lines = File.ReadAllLines(_filePath);
                foreach (var line in lines)
                {
                    
                        var parts = line.Split(';');
                        string name = parts[0];
                        int grade = int.Parse(parts[1]);

                        var student = new Student(name, grade);
                        list.Add(student);
                }
            Console.WriteLine("== Loaded Students ==");
            if (list.Count == 0)
            {
                Console.WriteLine("No students in file.");
            }
            else
            {
                foreach (var s in list)
                {
                    Console.WriteLine(s);
                }
            }

            return list;
            
        }
    }
}
