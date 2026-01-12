using LinQ.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinQ.Quiries
{
    public class SelectQuery
    {
        static void Main()
        {


            var abc = new { id = 1, name = "madan" };


            //select id , name from Customers
            // i want to get the studentid and name...

            //id and name
            var studetnsList = DataSource.Students;


            // id , name , age , departmentid , city


            // new keyword is used to create the anonymous object for you....
            var data = studetnsList.Select(stu => new { studentID = stu.StudentId, stdeentname = stu.Name });


            var data1 = studetnsList.Select(stu => new Student
            {
                StudentId = stu.StudentId,
                Name = stu.Name
            }
            );


            var data2 = studetnsList.Select(stu => new Student
            {
                StudentId = stu.StudentId,
                Name = stu.Name,
                Age = stu.Age,
                City = stu.City,
                DepartmentId = stu.DepartmentId
            });


            // Console.WriteLine(data);
            // Console.WriteLine("data");



        }
    }
}
