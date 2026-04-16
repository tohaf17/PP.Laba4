package laba4_counter;

public class Main {
    public static void main(String[] args) {
        Table table = new Table();
        Thread[] tasks = new Thread[5];

        for (int i = 0; i < 5; i++) {
            final int id = i;
            tasks[i] = new Thread(new Philosopher(id, table));
            tasks[i].start();
        }
    }
}