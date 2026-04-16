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
            int i = 0;
            while (i < 1)
            { 
                Console.WriteLine($"Philosopher {id} is thinking.");
                Thread.Sleep(500);

                if (table.CanEnterPhilosopher())
                {
                    try
                    {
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
                        i++;
                    }
                    finally
                    {
                        table.LeavePhilosopher();
                    }
                }
                else
                {
                    Console.WriteLine($"Philosopher {id} couldn't enter the table and will try again later.");
                    Thread.Sleep(1000);
                }

                

            }   
        }
    }
}
