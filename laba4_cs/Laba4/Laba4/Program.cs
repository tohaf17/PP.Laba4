using Laba4;
namespace laba4_cs
{
    public class NewProgram
    {
        public static void Main()
        {
            Table table = new Table();
            Thread[] tasks = new Thread[5];
            for (int i = 0; i < 5; i++)
            {
                int id = i; 
                tasks[i] = new Thread(() => new Philosopher(id, table).Start());
                tasks[i].Start();
            }
            
        }    
    }
}