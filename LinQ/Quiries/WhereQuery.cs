using LinQ.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinQ.Quiries
{
    class WhereQuery
    {


        //(2+3)  &&  (3+4);

        static void Main()
        {
            var studetnsList = DataSource.Students;

            // student age 22 more thant
            var studentsAGeMoretaht22 = studetnsList.Where(student => (student.Age > 22));




            // wehre i want to the recored age moreth 20 and dept is 1
            var students2 = studetnsList.Where(student => (student.Age > 20 && student.DepartmentId == 1));



            // wehre i want to the recored age moreth 20 or dept is 1
            var students3 = studetnsList.Where(student => ((student.Age > 20) || (student.DepartmentId == 1)));




            var data2 = studetnsList.Select(stu => new Student
            {
                StudentId = stu.StudentId,
                Name = stu.Name,
                Age = stu.Age,
                City = stu.City,
                DepartmentId = stu.DepartmentId
            }).Where(x => x.Age > 20);



            var data1 = studetnsList.Select(stu => new Student
            {
                StudentId = stu.StudentId,
                Name = stu.Name
            }
           ).Where(x => x.StudentId == 1);




            var data = studetnsList.Select(stu => new
            {
                studentID = stu.StudentId,
                stdeentname = stu.Name
            }).Where(x => x.stdeentname == "Alice");





        }



    }
}
