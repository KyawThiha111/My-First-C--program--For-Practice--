using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BroCode
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] previous_positions = { "Senior SE", "Project Manager", "AI Engineer" };

            string current_job = previous_positions[previous_positions.Length - 1];
            Console.WriteLine("Current Job is "+current_job);

            foreach(string position in previous_positions)
            {
                Console.WriteLine(position);
            }
        }
        }
    }


