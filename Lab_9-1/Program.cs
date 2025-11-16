using System;
namespace Lab_9_1
{ 
// Клас, що представляє окремого студента
class Student
{
    public string Name { get; set; }

    public Student(string name)
    {
        Name = name;
    }
}

// Клас, який містить групу студентів і підтримує доступ через індексатор
class StudentGroup
{
    private Student[] students; // внутрішній масив студентів

    public StudentGroup(int size)
    {
        students = new Student[size]; // створюємо масив заданого розміру
    }

    // ІНДЕКСАТОР
    // Дозволяє звертатися до об’єктів класу так само, як до елементів масиву
    public Student this[int index]
    {
        get
        {
            // Повертаємо студента за індексом
            return students[index];
        }
        set
        {
            // Присвоюємо нового студента за індексом
            students[index] = value;
        }
    }

    // Метод для виведення всіх студентів
    public void PrintAll()
    {
        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"{i}: {students[i]?.Name}");
        }
    }
}

class Program
{
    static void Main()
    {
        // Створюємо групу з 3 студентів
        StudentGroup group = new StudentGroup(3);

        // Заповнюємо групу через індексатор
        group[0] = new Student("Олена");
        group[1] = new Student("Iгор");
        group[2] = new Student("Марiя");

        // Отримуємо студента через індексатор
        Student first = group[0];
        Console.WriteLine("Перший студент: " + first.Name);

        // Виводимо всіх
        group.PrintAll();
    }
}
}

