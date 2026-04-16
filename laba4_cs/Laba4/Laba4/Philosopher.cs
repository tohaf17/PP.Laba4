using System;
using System.Collections.Generic;
using System.Text;

namespace Laba4
{
    public class Philosopher
    {
        private readonly Table table;
        private readonly int leftFork,rightFork;
        private readonly int id;

        public Philosopher(int id, Table table)
        {
            this.id = id;
            this.table = table;
            leftFork = id;
            rightFork = (id + 1) % 5;
        }
        public void Start()
        {
            for(int i = 0; i < 1; i++)
            {
                Console.WriteLine($"Philosopher {id} is thinking.");
                Thread.Sleep(500);
                table.AskWaiter();

                table.GetFork(leftFork);
                Console.WriteLine($"Philosopher {id} picked up left fork {leftFork}");
                table.GetFork(rightFork);
                Console.WriteLine($"Philosopher {id} picked up right fork {rightFork}");
                Console.WriteLine($"Philosopher {id} is eatting");
                Thread.Sleep(1000);
                table.PutFork(leftFork);
                Console.WriteLine($"Philosopher {id} put down left fork {leftFork}");
                table.PutFork(rightFork);
                Console.WriteLine($"Philosopher {id} put down right fork {rightFork}");

                table.ReleaseWaiter();
            }   
        }
    }
}
