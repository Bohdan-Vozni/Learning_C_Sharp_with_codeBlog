using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using System.Xml.Linq;
using System.IO;
using System.Xml.Serialization;
using System.Text.Json;
using Microsoft.VisualBasic;
using System.Linq.Expressions;

namespace Serializable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region // обява екземплярів класу 
            var group = new List<Group>();
            var student = new List<Student>();
            EnumName name = EnumName.Liam;



            for (int i = 1; i < 10; i++)
            {
                group.Add(new Group(i));
            }

            for (int i = 1; i < 91; i++)
            {
                name = name.PlusEnumToInt(i-1);  // Extention метод
                

                student.Add (

                    new Student
                     (
                        name: name.ToString(),
                        age: i ,
                        group: group[i  % group.Count]
                     )
                     
                );
            }

            foreach (var item in student) Console.WriteLine(item.ToString());  // ToString перевантажена 

            Console.ReadLine();
            #endregion

            // Бінарну і Soap серелізацію vs не під тримує через питтання безпеки

            #region // Серелізація в xml
            var xml = new XmlSerializer(typeof(List<Student>));
            var path = @"D:\вивчення с# проекти\Serializable\file for serializable\students1.xml";

            using (FileStream file = new FileStream(path,FileMode.Create))
            {
                xml.Serialize(file, student);
            }

            using (FileStream file = new FileStream(path, FileMode.Open))
            {
                var newStudent = xml.Deserialize(file) ;
                
                if (newStudent is List<Student> qa)
                {
                    foreach (var item in qa)
                    {
                        Console.WriteLine(item.ToString());
                    }
                }
            }
            #endregion

            Console.WriteLine("\n\n");

            var pathJson = @"D:\вивчення с# проекти\Serializable\file for serializable\students1.json";

            var options = new JsonSerializerOptions
            {
                WriteIndented = true, // додає відступи для читає мості
            };

            using (FileStream file = new FileStream(pathJson, FileMode.Create))
            {
                JsonSerializer.Serialize(file,student, options);
            }

             
            using (FileStream file = new FileStream(pathJson,FileMode.Open))
            {
                var newStudentJson = JsonSerializer.Deserialize<List<Student>>(file);
                
                if (newStudentJson is List<Student> qa)
                {
                    foreach(var item in qa) Console.WriteLine(item.ToString());
                }
            }
        }
    }
}
