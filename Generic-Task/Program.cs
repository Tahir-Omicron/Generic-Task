using GenericTask.Models;
using GenericTask.Services;

StudentService studentService = new StudentService();
TeacherService teacherService = new TeacherService();
GroupService groupService = new GroupService();
ScheduleService scheduleService = new ScheduleService();

Student student1 = new Student(1, "Aysel", "Əliyeva");
Student student2 = new Student(2, "Murad", "Həsənov");
studentService.Add(student1);
studentService.Add(student2);

Teacher teacher = new Teacher(1, "Nigar", "Məmmədova");
teacherService.Add(teacher);

Group group = new Group(1, "C#-01", studentService.GetAll());
groupService.Add(group);

scheduleService.Add(new Schedule(1, 204, group, teacher));
scheduleService.Add(new Schedule(2, 105, group, teacher));

Console.WriteLine("Tələbələr");
foreach (Student student in studentService.GetAll())
    Console.WriteLine(student);

Console.WriteLine();
Console.WriteLine("Müəllimlər");
foreach (Teacher item in teacherService.GetAll())
    Console.WriteLine(item);

Console.WriteLine();
Console.WriteLine("Qruplar");
foreach (Group item in groupService.GetAll())
    Console.WriteLine(item);

Console.WriteLine();
Console.WriteLine("Cədvəl");
foreach (Schedule schedule in scheduleService.GetAll())
    Console.WriteLine(schedule);

Schedule? found = scheduleService.GetById(2);
if (found != null)
{
    Console.WriteLine();
    Console.WriteLine($"Axtarış nəticəsi: {found}");
}

if (scheduleService.Remove(2))
    Console.WriteLine("2 nömrəli qeyd silindi.");

Console.WriteLine($"Qalan cədvəl qeydləri: {scheduleService.GetAll().Count}");
