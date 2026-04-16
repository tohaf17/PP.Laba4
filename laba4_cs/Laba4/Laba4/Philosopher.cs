using System;
using System.Collections.Generic;
using System.Text;

namespace Laba4
{
    public class Philosopher
    {
        private readonly Table table;
        private readonly int firstFork,secondFork;
        private readonly int id;

        public Philosopher(int id, Table table)
        {
            this.id = id;
            this.table = table;
            int leftFork = id;
            int rightFork = (id + 1) % 5;
            if (id == 4)
            {
                firstFork = rightFork;
                secondFork = leftFork;
            }
            else
            {
                firstFork = leftFork;
                secondFork = rightFork;
            }
        }
        public void Start()
        {
            for(int i = 0; i < 1; i++)
            {
                Console.WriteLine($"Philosopher {id} is thinking.");
                Thread.Sleep(500);
                

                table.GetFork(firstFork);
                Console.WriteLine($"Philosopher {id} picked up first fork {firstFork}");
                table.GetFork(secondFork);
                Console.WriteLine($"Philosopher {id} picked up second fork {secondFork}");
                Console.WriteLine($"Philosopher {id} is eatting");
                Thread.Sleep(1000);
                table.PutFork(secondFork);
                Console.WriteLine($"Philosopher {id} put down second fork {secondFork}");
                table.PutFork(firstFork);
                Console.WriteLine($"Philosopher {id} put down first fork {firstFork}");

            }   
        }
    }
}
