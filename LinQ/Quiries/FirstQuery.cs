using LinQ.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace LinQ.Quiries
{
    internal class FirstQuery
    {
        static void Main()
        {
            var firstrecordofStudents = DataSource.Students.First();

            var studentWithAge23 = DataSource.Students.First(x => x.Age == 23);  // First student whose age is 23
           
            // var studentWithAGe70_1 =  DataSource.Students.First(x => x.Age == 70);

            var studentWithAGe70_2 = DataSource.Students.FirstOrDefault(x => x.Age == 70); // Returns null if no student found

            var ListofStudetnNamesOnly = DataSource.Students.Select(x => new { StudentName = x.Name });

            //var singleStudetnfromListofStudetnNamesOnly = ListofStudetnNamesOnly.Single();

            var studentNames1 = new List<string> { "Alice", "Bob", "Charlie" };  // List of student names
            
            var studentNames = new List<string> { "Alice"};  // List of student names

           //var s1 =   studentNames1.Single();// Throws an exception because there are multiple elements
            var s2 = studentNames.SingleOrDefault();


            var singelStudent = studentNames.Single();



            //Find
            Student studentWithAge22 = DataSource.Students.Find(x => x.Age == 22); // Finds the first student whose age is 22

        

            string str = "Hello, World!";

            bool isStrContainstheHelloword =  str.Contains("Hello"); // True



            var s6 = DataSource.Students.Select(x => new { StudentName = x.Name }) // 
                                        .Where(a=>a.StudentName.Contains("a"));


            var s7 = DataSource.Students.Select(x => new { StudentName = x.Name }); // 
            var s8 = s7.Where(a => a.StudentName.Contains("a"));


            //Distinct   // avoid duplicates

            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

            var distinctNumbers = numbers.Distinct(); // 1, 2, 3, 4, 5

            var studentAges = DataSource.Students.Select(x => new { Age = x.Age }); // 21,22,20,23,21,22,20,23

            var distinctAges = studentAges.Distinct(); // 21,22,20,23



            //Take
            var firstThreeStudents = DataSource.Students.Take(3); // Takes the first 3 students

            //Take
            var s10 = DataSource.Students.TakeWhile(x=>x.Age == 21); // Takes the first 3 students
            //first read then it will take

            //skip
            var skipFirst3Studnets = DataSource.Students.Skip(3); // skip the first 3 students
            //first read then it will skip
            var s11 = DataSource.Students.SkipWhile(x => x.Age == 21);
        }
    }
}
