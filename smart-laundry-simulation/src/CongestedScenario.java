import java.util.concurrent.atomic.AtomicBoolean;

/**
 * Bonus 1: the congested scenario.
 *
 * <p>Both payment kiosks are out of service for the day, so customers pile up in the payment
 * queue. The customer who becomes the Nth person in that queue (N = 30 by default) calls the
 * owner. {@link AtomicBoolean#compareAndSet} guarantees the owner is called exactly once even
 * if several customers join the queue at the same moment.</p>
 *
 * <p>ASSUMPTION: the brief does not say what the owner does. Here the owner arrives after a
 * delay (5 s by default) and resets both kiosks, which lets the queue drain, so the run always
 * ends. A watchdog in {@link LaundryFacility} is a second safety net against hanging.</p>
 */
public class CongestedScenario {

    private final LaundryFacility facility;
    private final int threshold;
    private final AtomicBoolean ownerCalled = new AtomicBoolean(false);
    private volatile Thread ownerThread;

    public CongestedScenario(LaundryFacility facility) {
        this.facility = facility;
        this.threshold = facility.getConfig().effectiveOwnerThreshold();
    }

    /** Called once, before any customer exists. */
    public void begin() {
        facility.getKiosks().takeAllOutOfService();
        facility.getLogger().log(0, EventType.SYSTEM, String.format(
                "CONGESTED SCENARIO: both payment kiosks are OUT OF SERVICE for the day. "
                        + "The owner will be called when %d customers are waiting to pay.", threshold));
    }

    /** Called from the joining customer's own thread each time the payment queue grows. */
    public void onPaymentQueueJoin(int customerId, int queueLength) {
        if (queueLength >= threshold && ownerCalled.compareAndSet(false, true)) {
            facility.getLogger().log(customerId, EventType.OWNER_CALL, String.format(
                    "*** OWNER NOTIFICATION: %d customers are waiting at the payment queue - CALLING THE OWNER! ***",
                    queueLength));
            Thread owner = new Thread(this::ownerWork, "Owner-Thread");
            ownerThread = owner;
            owner.start();
        }
    }

    /** Runs in the owner's own thread. */
    private void ownerWork() {
        SimulationConfig cfg = facility.getConfig();
        SimulationLogger log = facility.getLogger();
        try {
            log.log(0, EventType.OWNER, String.format("Owner is on the way (arrives in %.1fs)",
                    cfg.ownerArrivalDelayMs / 1000.0));
            cfg.sleep(cfg.ownerArrivalDelayMs);
            log.log(0, EventType.OWNER, "OWNER ARRIVED - resetting both payment kiosks");
            int restored = facility.getKiosks().restoreAllToService();
            log.log(0, EventType.OWNER, restored + " kiosks back in service - the payment queue will now clear");
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            log.log(0, EventType.OWNER, "Owner interrupted before the kiosks were repaired");
        }
    }

    public Thread getOwnerThread() {
        return ownerThread;
    }
}
