package laba4;

public class Philosopher implements Runnable {
    private final Table table;
    private final int firstFork, secondFork;
    private final int id;

    public Philosopher(int id, Table table) {
        this.id = id;
        this.table = table;
        int leftFork = id;
        int rightFork = (id + 1) % 5;
        if(id==4){
            firstFork=rightFork;
            secondFork=leftFork;

        }
        else{
            firstFork=leftFork;
            secondFork=rightFork;
        }
    }

    @Override
    public void run() {
        try {
            for (int i = 0; i < 1; i++) {
                System.out.println("Philosopher " + id + " is thinking.");
                Thread.sleep(500);

                table.getFork(firstFork);
                System.out.println("Philosopher " + id + " picked up left fork " + firstFork);

                table.getFork(secondFork);
                System.out.println("Philosopher " + id + " picked up right fork " + secondFork);

                System.out.println("Philosopher " + id + " is eating");
                Thread.sleep(1000);

                table.putFork(secondFork);
                System.out.println("Philosopher " + id + " put down left fork " + secondFork);

                table.putFork(firstFork);
                System.out.println("Philosopher " + id + " put down right fork " + secondFork);


            }
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            System.out.println("Philosopher " + id + " was interrupted.");
        }
    }
}