package laba4;

public class Main {
    public static void main(String[] args) {
        Table table = new Table();
        Thread[] tasks = new Thread[5];

        for (int i = 0; i < 5; i++) {
            Philosopher p = new Philosopher(i, table);
            tasks[i] = new Thread(p);
            tasks[i].start();
        }
    }
}