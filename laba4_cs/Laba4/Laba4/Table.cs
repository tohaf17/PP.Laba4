
namespace Laba4
{
    public class Table
    {
        private readonly Semaphore[] forks = new Semaphore[5];

        public Table()
        {
            for (int i = 0; i < 5; i++)
            {
                forks[i] = new Semaphore(1, 1);
            }
        }
        public void GetFork(int forkId)=>forks[forkId].WaitOne();
        public void PutFork(int forkId)=>forks[forkId].Release();

    }
}
