using System.Text;
using ClassTasks4;
#region Task1
Console.OutputEncoding = Encoding.UTF8;

Order order1 = new Order(1, "Kitab", 2, 15);
Console.WriteLine(order1);
Console.WriteLine();

Order order2 = new Order(2, "Qələm", 3);
order2.IncreaseCount();
order2.IncreaseCount(5);
Console.WriteLine(order2);
Console.WriteLine();

int diff;
order1.ChangePrice(20, out diff);
Console.WriteLine(diff);
Console.WriteLine(order1.Price);
Console.WriteLine();

OnlineOrder onlineOrder = new OnlineOrder(1, "Kitab", 2, 15, 12);
Console.WriteLine(onlineOrder.GetDetails());

Console.WriteLine();
#endregion

#region Task 2

Person person = new Person("Murad", 25);
Console.WriteLine(person);
Console.WriteLine();

Student student = new Student("Aysel", "Quliyeva", 20, 95);
Console.WriteLine(student);
Console.WriteLine();

#endregion

#region Task 3

Console.WriteLine();

ClassTasks4.Task3.Student groupStudent = new ClassTasks4.Task3.Student("Abbas Quliyev", "P216", 20);
Console.WriteLine(groupStudent);

#endregion