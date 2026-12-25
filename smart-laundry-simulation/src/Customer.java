import java.util.Random;

/**
 * One customer = one thread. The customer walks through the three stages
 * (wash, dry, pay) and performs EVERY activity itself; no other thread ever acts
 * for it. All log lines therefore carry this customer's own thread name.
 *
 * <p>Deadlock rule: a customer never holds one resource while waiting for another.
 * The washer is released (finally block) before the customer queues for a dryer, and
 * the dryer before queuing for a kiosk, so a circular wait is impossible.</p>
 */
public class Customer implements Runnable {

    private final int id;
    private final LaundryFacility facility;
    private final SimulationConfig cfg;
    private final SimulationLogger log;
    /** Private to this thread, so no synchronisation is needed for random numbers. */
    private final Random rng;

    public Customer(int id, LaundryFacility facility) {
        this.id = id;
        this.facility = facility;
        this.cfg = facility.getConfig();
        this.log = facility.getLogger();
        this.rng = new Random(cfg.seed * 31L + id);
    }

    @Override
    public void run() {
        long startNanos = System.nanoTime();
        facility.getStatistics().customerArrived();
        log.log(id, EventType.ARRIVAL, "Customer arrived at the laundromat");
        try {
            wash();
            dry();
            pay();
            long totalMs = cfg.toSimulatedMs((System.nanoTime() - startNanos) / 1_000_000L);
            facility.getStatistics().recordCompletion(totalMs);
            log.log(id, EventType.EXIT, String.format(
                    "Payment successful - customer leaves. Total time in facility: %.1fs", totalMs / 1000.0));
        } catch (InterruptedException e) {
            // Correct handling: restore the flag and stop. Resources were already released by finally blocks.
            Thread.currentThread().interrupt();
            facility.getStatistics().customerAborted();
            log.log(id, EventType.SYSTEM, "Interrupted - customer leaves early (no resource is still held)");
        }
    }

    // ------------------------------------------------------------------ washing
    private void wash() throws InterruptedException {
        ResourcePool<WashingMachine> pool = facility.getWashers();
        int attempt = 0;
        boolean done = false;
        while (!done) {
            attempt++;
            WashingMachine machine = pool.acquire(id);          // waits (fairly) if all 6 are busy
            try {
                log.log(id, EventType.WASH_ALLOC, String.format("%s allocated (attempt %d, washers busy %d/%d)",
                        machine.getName(), attempt, pool.getInUse(), pool.capacity()));
                int duration = between(SimulationConfig.WASH_MIN_MS, SimulationConfig.WASH_MAX_MS);
                boolean fails = rng.nextDouble() < cfg.failureRate;      // 5% by default
                log.log(id, EventType.WASH_START, String.format("%s started washing (cycle %.1fs)",
                        machine.getName(), duration / 1000.0));
                if (fails) {
                    int failAfter = (int) (duration * (0.3 + 0.5 * rng.nextDouble()));   // breaks mid-cycle
                    cfg.sleep(failAfter);
                    machine.markFailed();
                    facility.getStatistics().washFailure();
                    log.log(id, EventType.WASH_FAIL, String.format(
                            "%s FAILED mid-cycle after %.1fs - customer waits %.1fs and retries",
                            machine.getName(), failAfter / 1000.0, SimulationConfig.WASH_FAILURE_WAIT_MS / 1000.0));
                    cfg.sleep(SimulationConfig.WASH_FAILURE_WAIT_MS);
                    log.log(id, EventType.WASH_RETRY, String.format(
                            "%s released after failure - customer re-joins the washing queue", machine.getName()));
                } else {
                    cfg.sleep(duration);
                    log.log(id, EventType.WASH_DONE, String.format("%s washing complete - machine released",
                            machine.getName()));
                    done = true;
                }
            } finally {
                pool.release(machine);                           // ALWAYS released, even on failure/interrupt
            }
        }
    }

    // ------------------------------------------------------------------ drying
    private void dry() throws InterruptedException {
        ResourcePool<Dryer> pool = facility.getDryers();
        Dryer dryer = pool.acquire(id);                          // waits if all 4 are busy
        try {
            log.log(id, EventType.DRY_ALLOC, String.format("%s allocated (dryers busy %d/%d)",
                    dryer.getName(), pool.getInUse(), pool.capacity()));
            int duration = between(SimulationConfig.DRY_MIN_MS, SimulationConfig.DRY_MAX_MS);
            log.log(id, EventType.DRY_START, String.format("%s started drying (%.1fs)",
                    dryer.getName(), duration / 1000.0));
            cfg.sleep(duration);
            log.log(id, EventType.DRY_DONE, String.format("%s drying complete - dryer released", dryer.getName()));
        } finally {
            pool.release(dryer);
        }
    }

    // ------------------------------------------------------------------ payment
    private void pay() throws InterruptedException {
        ResourcePool<PaymentKiosk> pool = facility.getKiosks();
        int attempt = 0;
        boolean paid = false;
        while (!paid) {
            attempt++;
            PaymentKiosk kiosk = pool.acquire(id);               // waits if both kiosks are busy / out of service
            try {
                log.log(id, EventType.PAY_ALLOC, String.format("%s allocated (attempt %d, kiosks busy %d/%d)",
                        kiosk.getName(), attempt, pool.getInUse(), pool.capacity()));
                int duration = between(SimulationConfig.PAY_MIN_MS, SimulationConfig.PAY_MAX_MS);
                boolean fails = rng.nextDouble() < cfg.failureRate;
                log.log(id, EventType.PAY_START, String.format("%s processing payment (%.1fs)",
                        kiosk.getName(), duration / 1000.0));
                if (fails) {
                    cfg.sleep(duration / 2);
                    kiosk.markFailed();
                    facility.getStatistics().kioskFailure();
                    log.log(id, EventType.PAY_FAIL, String.format(
                            "%s FAILED - customer must wait exactly %.1fs before retrying",
                            kiosk.getName(), SimulationConfig.KIOSK_RETRY_WAIT_MS / 1000.0));
                    long waitStart = System.nanoTime();
                    cfg.sleep(SimulationConfig.KIOSK_RETRY_WAIT_MS);
                    long waited = cfg.toSimulatedMs((System.nanoTime() - waitStart) / 1_000_000L);
                    log.log(id, EventType.PAY_RETRY, String.format(
                            "Waited %.2fs - %s released, customer retries payment", waited / 1000.0, kiosk.getName()));
                } else {
                    cfg.sleep(duration);
                    log.log(id, EventType.PAY_DONE, String.format("%s payment complete - kiosk released",
                            kiosk.getName()));
                    paid = true;
                }
            } finally {
                pool.release(kiosk);
            }
        }
    }

    /** Random whole number in [min, max] (inclusive) from this customer's private generator. */
    private int between(int min, int max) {
        return min + rng.nextInt(max - min + 1);
    }
}
