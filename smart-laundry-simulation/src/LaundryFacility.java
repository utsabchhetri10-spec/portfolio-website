import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/**
 * The laundromat: owns the three resource pools, the statistics and the logger, and runs one
 * complete simulation ({@link #runSimulation()}).
 */
public class LaundryFacility {

    private final SimulationConfig config;
    private final SimulationLogger logger;
    private final Statistics statistics = new Statistics();
    private final ResourcePool<WashingMachine> washers;
    private final ResourcePool<Dryer> dryers;
    private final ResourcePool<PaymentKiosk> kiosks;
    private final CongestedScenario congestion;            // null in the normal scenario

    private final List<Thread> customerThreads = Collections.synchronizedList(new ArrayList<>());
    private volatile long startNanos = System.nanoTime();
    private volatile boolean running;
    private volatile long finalElapsedMs;                // frozen when the run ends (for the GUI)

    public LaundryFacility(SimulationConfig config) {
        this.config = config;
        this.logger = new SimulationLogger(config);

        List<WashingMachine> w = new ArrayList<>();
        for (int i = 1; i <= SimulationConfig.WASHING_MACHINES; i++) w.add(new WashingMachine(i));
        List<Dryer> d = new ArrayList<>();
        for (int i = 1; i <= SimulationConfig.DRYERS; i++) d.add(new Dryer(i));
        List<PaymentKiosk> k = new ArrayList<>();
        for (int i = 1; i <= SimulationConfig.PAYMENT_KIOSKS; i++) k.add(new PaymentKiosk(i));

        washers = new ResourcePool<>("washing machine", w, logger, EventType.WASH_QUEUE, null);
        dryers = new ResourcePool<>("dryer", d, logger, EventType.DRY_QUEUE, null);
        kiosks = new ResourcePool<>("payment kiosk", k, logger, EventType.PAY_QUEUE, this::onPaymentQueueJoin);
        congestion = config.congested ? new CongestedScenario(this) : null;
    }

    private void onPaymentQueueJoin(int customerId, int queueLength) {
        if (congestion != null) {
            congestion.onPaymentQueueJoin(customerId, queueLength);
        }
    }

    /** Creates and starts the thread of one customer (called by the entry-gate thread). */
    void admitCustomer(int id) {
        Thread t = new Thread(new Customer(id, this), String.format("Customer-Thread-%02d", id));
        customerThreads.add(t);
        t.start();
    }

    /**
     * Runs the whole simulation in the calling thread and prints the summary.
     * A watchdog deadline (max-runtime) guarantees the call always returns.
     */
    public void runSimulation() {
        running = true;
        printBanner();
        logger.startClock();
        startNanos = System.nanoTime();
        long deadline = startNanos + (long) (config.maxRuntimeSeconds * 1_000_000_000.0 / config.timeScale);
        boolean stopped = false;
        Thread gate = new Thread(new CustomerGenerator(this), "Entry-Gate-Thread");
        try {
            if (congestion != null) {
                congestion.begin();
            }
            gate.start();
            stopped = !joinUntil(gate, deadline);
            if (!stopped) {
                for (Thread t : new ArrayList<>(customerThreads)) {
                    if (!joinUntil(t, deadline)) {
                        stopped = true;
                        break;
                    }
                }
            }
            if (!stopped && congestion != null && congestion.getOwnerThread() != null) {
                stopped = !joinUntil(congestion.getOwnerThread(), deadline);
            }
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();      // user pressed Stop in the GUI
            stopped = true;
        }

        if (stopped) {
            logger.log(0, EventType.SYSTEM, "WATCHDOG/STOP: time limit reached or stop requested - interrupting all threads");
            gate.interrupt();
            for (Thread t : new ArrayList<>(customerThreads)) t.interrupt();
            if (congestion != null && congestion.getOwnerThread() != null) congestion.getOwnerThread().interrupt();
            awaitQuietly(gate);
            for (Thread t : new ArrayList<>(customerThreads)) awaitQuietly(t);
        }

        long elapsed = logger.elapsedSimulatedMs();
        finalElapsedMs = elapsed;
        running = false;
        System.out.println(statistics.buildSummary(config, elapsed, stopped, washers, dryers, kiosks));
    }

    private static boolean joinUntil(Thread t, long deadlineNanos) throws InterruptedException {
        long remainingMs = (deadlineNanos - System.nanoTime()) / 1_000_000L;
        if (remainingMs > 0) {
            t.join(remainingMs);
        }
        return !t.isAlive();
    }

    private static void awaitQuietly(Thread t) {
        try {
            t.join(3000);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
        }
    }

    private void printBanner() {
        System.out.println("============================================================");
        System.out.println(" SMART LAUNDRY FACILITY SIMULATION - " + (config.congested ? "CONGESTED SCENARIO" : "NORMAL SCENARIO"));
        System.out.printf(" %d washers, %d dryers, %d payment kiosks, %d customers%n",
                SimulationConfig.WASHING_MACHINES, SimulationConfig.DRYERS, SimulationConfig.PAYMENT_KIOSKS, config.customers);
        System.out.println(" Settings: " + config.describe());
        System.out.println(" Columns : [sim time] customer | thread name | event | details");
        System.out.println("============================================================");
    }

    // ---- getters ----
    public SimulationConfig getConfig() { return config; }
    public SimulationLogger getLogger() { return logger; }
    public Statistics getStatistics() { return statistics; }
    public ResourcePool<WashingMachine> getWashers() { return washers; }
    public ResourcePool<Dryer> getDryers() { return dryers; }
    public ResourcePool<PaymentKiosk> getKiosks() { return kiosks; }
    public boolean isRunning() { return running; }
    public long elapsedSimulatedMs() { return running ? logger.elapsedSimulatedMs() : finalElapsedMs; }
}
