using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Attribute_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person()
            {
                Age = 18,
                Name = "Bohdan",
                Id = 1
            };

            //Атрибути класа
            var type = typeof(Person);

            var attribute = type.GetCustomAttributes(false);

            Console.WriteLine("\nAtributes for class:");

            foreach ( var item in attribute)
            {
                Console.WriteLine(item.ToString());
            }
            // Атрибути властивостей

            var type1 = typeof(Person); //  typeof — це оператор у C#, який використовується для отримання метаданих про тип під час компіляції

            foreach (var item in type1.GetProperties())
            {
                Console.WriteLine($"\nВластивiсть ------ Name: {item.Name} Type {item.PropertyType}");

                var a = item.GetCustomAttributes(false); // false це щоб не враховувати класи наслідники

                foreach ( var item1 in a)
                {
                    Console.WriteLine($"\tАтрибут ---- {item1.ToString()}"); // .ToString() ми перевантажили для свого атрибута
                }
            }


            // Рефлексія 
            Console.WriteLine("\nAll about class:");

            foreach (var item in type.GetMembers() )
            {
                Console.WriteLine($"Name {item.Name}  Type  {item.GetType()}");
            }

            Console.WriteLine("\nFields:");

            foreach (var field in type.GetFields())
            {
                Console.WriteLine($"Field: {field.Name}, Type: {field.FieldType}");
            }

            Console.WriteLine("\nConstructors:");
            foreach (var constructor in type.GetConstructors())
            {
                Console.WriteLine($"Constructor: {constructor}");
            }


            Console.WriteLine("\nMethods:");
            foreach (var method in type.GetMethods())
            {
                Console.WriteLine($"Method: {method.Name}, Return Type: {method.ReturnType}");
            }
        }
    }
}
