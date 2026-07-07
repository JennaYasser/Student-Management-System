using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> studentDetails = new List<Student>();

            bool isRunning = true;
            while (isRunning)
            {
                try
                {
                    Console.WriteLine("===== Student Management =====");
                    Console.WriteLine("1. Add Student");
                    Console.WriteLine("2. View Students");
                    Console.WriteLine("3. Search Student");
                    Console.WriteLine("4. Update Student");
                    Console.WriteLine("5. Delete Student");
                    Console.WriteLine("6. Exit");

                    Console.Write("Enter your choice (1-6): ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine($"Your Choice: {choice}");

                    if (choice == 1)
                    {
                        AddStudent(studentDetails);
                    }
                    else if (choice == 2)
                    {
                        ViewStudents(studentDetails);
                    }
                    else if (choice == 3)
                    {
                        SearchStudent(studentDetails);
                    }
                    else if (choice == 4)
                    {
                        UpdateStudent(studentDetails);
                    }
                    else if (choice == 5)
                    {
                        DeleteStudent(studentDetails);
                    }
                    else if (choice == 6)
                    {
                        isRunning = false;
                        Console.WriteLine("Have a nice day!");
                    }
                    else
                    {
                        Console.WriteLine("Please only enter a number from 1 -> 6");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please only enter a valid number between 1 -> 6");
                }


            }

        }
        static void AddStudent(List<Student> studentDetails)
        {
            try
            {
                Console.Write("Enter your ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter your Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter your Age: ");
                int age = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter your Email: ");
                string email = Console.ReadLine();

                Student student = new Student(name, age, email, id);
                studentDetails.Add(student);

            }
            catch (FormatException)
            {
                Console.WriteLine("Please write a valid number.");
            }
            catch (Exception)
            {
                Console.WriteLine("Uh oh, Something went wrong!");
            }
        }
        static void ViewStudents(List<Student> studentDetails)
        {
            for (int i = 0; i < studentDetails.Count; i++)
            {
                Console.WriteLine(studentDetails[i]);
            }
        }
        static void SearchStudent(List<Student> studentDetails)
        {
            Console.Write("Enter the student's ID you're looking for: ");
            int ID = Convert.ToInt32(Console.ReadLine());

            bool found = false;
            foreach (Student student in studentDetails)
            {
                if (student.ID == ID)
                {
                    found = true;
                    Console.WriteLine($"ID: {student.ID}\nName: {student.Name}\nAge: {student.Age}\nEmail: {student.Email}");
                    break;
                }
            }
            found = false;
            Console.WriteLine("ID doesn't exist.");

        }
        static void UpdateStudent(List<Student> studentDetails)
        {
            Console.Write("Please enter the student's ID you would like to update: ");
            int updateID = Convert.ToInt32(Console.ReadLine());

            bool isFound = false;
            foreach (Student student in studentDetails)
            {
                if (student.ID == updateID)
                {
                    isFound = true;
                    Console.Write("Enter new name: ");
                    student.Name = Console.ReadLine();
                    Console.Write("Enter new age: ");
                    student.Age = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter new email: ");
                    student.Email = Console.ReadLine();

                    Console.WriteLine("Student information updated successfully.\n\n");
                }
            }
            isFound = false;
            Console.WriteLine("ID doesn't exist.");
        }
        static void DeleteStudent(List<Student> studentDetails)
        {
            Console.Write("Please enter the ID of the student you would like to delete: ");
            int deleteID = Convert.ToInt32(Console.ReadLine());


            for(int i = 0; i < studentDetails.Count; i++)
            {
                if (studentDetails[i].ID==deleteID)
                {
                    studentDetails.RemoveAt(i);
                    Console.WriteLine("Student deleted successfully.");
                    break;
                }
            }
        }
    }
    class Student
    {
        public string Name;
        public int Age;
        public string Email;
        public int ID;

        public Student(string name, int age, string email, int id)
        {
            Name = name;
            Age = age;
            Email = email;
            ID = id;
        }

        public override string ToString()
        {
            return $"ID: {ID}\nName: {Name}\nAge: {Age}\nEmail: {Email}\n\n";
        }
    }
}

