using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Indexer_yield_IEnumerable
{
    internal class Parking : IEnumerable<Car>
    {
        private const int PARKING_PLACE = 100;

        public int Count => cars.Count;

        List<Car> cars = new List<Car>();

        public Car this[int index]
        {
            get
            {
                if (index < cars.Count && index >= 0) return cars[index];
                else return null;
            }
        }

        public Car this [ string number ]
        {
            get
            {
                if ( string.IsNullOrWhiteSpace(number)) return null;
                return cars.FirstOrDefault(c => c.number == number);
            }

            set
            {
                var item = cars.FirstOrDefault(c => c.number == number);
                if (item != null)
                {
                    var index = cars.FindIndex(c => c.number == number);
                    cars[index] = value;
                }
            }
        }

        public void AddCar (Car car)
        {
            if ( cars.Count > PARKING_PLACE)
            {
                Console.WriteLine("Not free place");
                return;
            }

            if (car is Car _car) cars.Add(_car);

            else Console.WriteLine("Dont right value");
        }

        public void DeleteCar (string number)
        {
            if (cars.Count == 0 )
            {
                Console.WriteLine("No car");
                return;
            }

            if (string.IsNullOrWhiteSpace(number) )
            {
                Console.WriteLine("No exist this number");
                return;
            }

            var car = cars.FirstOrDefault(c => c.number == number);

            if (car != null )
            {
                cars.Remove(car);
            }
        }

        public IEnumerable<int> GetNulmber()
        {
            for (int i = 0; i <= cars.Count; i++)
            {
                yield return i;
            }
        }
       

        public IEnumerator<Car> GetEnumerator()
        {
            return cars.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
           return GetEnumerator();
        }
    }
}
