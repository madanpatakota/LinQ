using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinQ.DataModels;

namespace LinQ
{
    public  class DataSource
    {

        public static List<Department> Departments = new List<Department>()
        {
            new Department(){ DepartmentId=1, DepartmentName="CSE"},
            new Department(){ DepartmentId=2, DepartmentName="ECE"},
            new Department(){ DepartmentId=3, DepartmentName="MECH"},
            new Department(){ DepartmentId=4, DepartmentName="CIVIL"},
        };

        public static List<Student> Students = new List<Student>()
        {
            new Student(){ StudentId=101, Name="Alice", Age=21, DepartmentId=1, City="New York"},
            new Student(){ StudentId=110, Name="Robert", Age=21, DepartmentId=3, City="New York"},
            new Student(){ StudentId=109, Name="Williams", Age=21, DepartmentId=3, City="New York"},
            
            new Student(){ StudentId=102, Name="Bob"   , Age=22, DepartmentId=2, City="Los Angeles"},
            new Student(){ StudentId=103, Name="Charlie", Age=20, DepartmentId=1, City="Chicago"},
            new Student(){ StudentId=104, Name="David", Age=23, DepartmentId=3, City="Houston"},
            new Student(){ StudentId=105, Name="Eve", Age=21, DepartmentId=4, City="Phoenix"},
            new Student(){ StudentId=106, Name="Frank", Age=22, DepartmentId=2, City="Philadelphia"},
            new Student(){ StudentId=107, Name="Grace", Age=20, DepartmentId=3, City="San Antonio"},
            new Student(){ StudentId=108, Name="Hannah", Age=23, DepartmentId=4, City="San Diego"},
        };


    }
}
