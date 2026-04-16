
using System.Runtime.CompilerServices;

namespace Laba4
{
    public class Table
    {
        private readonly Semaphore[] forks=new Semaphore[5];
        private readonly object locker=new object();
        private int places = 0;
        public Table()
        {
            for (int i = 0; i < 5; i++)
            {
                forks[i] = new Semaphore(1, 1);
            }

        }
        public bool CanEnterPhilosopher()
        {
            lock (locker)
            {
                if (places < 4)
                {
                    places++;
                    return true;
                }
                return false;
            }

        } 
        public void LeavePhilosopher()
        {
            lock (locker)
            {
                places--;
            }
        }
        public void GetFork(int id)=>forks[id].WaitOne();
        public void PutFork(int id)=>forks[id].Release();

    }
}
