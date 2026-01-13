using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinQ.Quiries
{
    internal class ComplexQueries
    {
        static void Main()
        {
            var students = DataSource.Students;
            var depts    = DataSource.Departments;


            // JOin Query you have to focus common id and as well as what kind of result i have to return..

            //name , age , departmentname

           var restult =  students.Join(depts, s => s.DepartmentId,
                     d => d.DepartmentId,
                     (s, d) => new
                     {
                         age = s.Age,
                         name = s.Name,
                         deptname = d.DepartmentName
                     });


          var studetnsGropubyCity =  students.GroupBy(student => new { student.City, student.DepartmentId });



            var restult1 = students
                       .Join(depts, s => s.DepartmentId,
                                    d => d.DepartmentId,
                                   (s, d) => new
                                   {
                                       age = s.Age,
                                       name = s.Name,
                                       deptname = d.DepartmentName
                                   })
                      .GroupBy(x=>x.deptname);

            // i need one queyr combination of join and groupby

            // prepare your own case studey...

            // group by with city

            // group by with city and deptid


            //class group locaiotn  hyderabad and gender is male 



        }

    }
}
