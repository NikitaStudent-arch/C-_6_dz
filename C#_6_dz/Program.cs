namespace C__6_dz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentGroup list = new StudentGroup("КН-2025", 3);
            Student st1 = new Student(1, "Bob", 2.5);
            Student st2 = new Student(2, "Max", 4);
            Student st3 = new Student(3, "Jack", 5);
            list.AddStudent(st1);
            list.AddStudent(st2);
            list.AddStudent(st3);

            Console.WriteLine($"GroupName = {list.groupName}, Count = {list.Count}");

            list[0].Gpa = 3;
            Console.WriteLine($"Id = {list[0].id}, Name = {list[0].Name}, Gpa = {list[0].Gpa}");

            Console.WriteLine($"Id = {list["Max"].id}, Name = {list["Max"].Name}, Gpa = {list["Max"].Gpa}");

            //Console.WriteLine($"Id = {list["Tom"].id}, Name = {list["Tom"].Name}, Gpa = {list["Tom"].Gpa}");
            //Console.WriteLine($"Id = {list[null].id}, Name = {list[null].Name}, Gpa = {list[null].Gpa}");

            try
            {
                Student st4 = new Student(3, "Mark", 5);
                list.AddStudent(st4);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}