package laba4_counter;

import java.util.concurrent.Semaphore;

public class Table {
    private final Semaphore[] forks = new Semaphore[5];
    private final Object locker = new Object();
    private int places = 0;

    public Table() {
        for (int i = 0; i < 5; i++) {
            forks[i] = new Semaphore(1);
        }
    }

    public boolean canEnterPhilosopher() {
        synchronized (locker) {
            if (places < 4) {
                places++;
                return true;
            }
            return false;
        }
    }

    public void leavePhilosopher() {
        synchronized (locker) {
            places--;
        }
    }

    public void getFork(int id) throws InterruptedException {
        forks[id].acquire();
    }

    public void putFork(int id) {
        forks[id].release();
    }
}