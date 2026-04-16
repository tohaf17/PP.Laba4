package laba4;

public class Philosopher implements Runnable {
    private final Table table;
    private final int leftFork, rightFork;
    private final int id;

    public Philosopher(int id, Table table) {
        this.id = id;
        this.table = table;
        this.leftFork = id;
        this.rightFork = (id + 1) % 5;
    }

    @Override
    public void run() {
        try {
            for (int i = 0; i < 1; i++) {
                System.out.println("Philosopher " + id + " is thinking.");
                Thread.sleep(500);

                table.askWaiter();

                table.getFork(leftFork);
                System.out.println("Philosopher " + id + " picked up left fork " + leftFork);

                table.getFork(rightFork);
                System.out.println("Philosopher " + id + " picked up right fork " + rightFork);

                System.out.println("Philosopher " + id + " is eating");
                Thread.sleep(1000);

                table.putFork(leftFork);
                System.out.println("Philosopher " + id + " put down left fork " + leftFork);

                table.putFork(rightFork);
                System.out.println("Philosopher " + id + " put down right fork " + rightFork);

                table.releaseWaiter();
            }
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            System.out.println("Philosopher " + id + " was interrupted.");
        }
    }
}