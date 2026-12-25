import java.util.Random;

/**
 * The "entry gate": a single thread that lets customers in one at a time, waiting a random
 * 0-3 seconds between arrivals. It only CREATES and STARTS customer threads; every
 * customer then runs independently in its own thread.
 */
public class CustomerGenerator implements Runnable {

    private final LaundryFacility facility;

    public CustomerGenerator(LaundryFacility facility) {
        this.facility = facility;
    }

    @Override
    public void run() {
        SimulationConfig cfg = facility.getConfig();
        SimulationLogger log = facility.getLogger();
        Random rng = new Random(cfg.seed);
        int admitted = 0;
        try {
            for (int id = 1; id <= cfg.customers; id++) {
                int gap = 0;
                if (id > 1) {   // the first customer arrives immediately
                    gap = SimulationConfig.ARRIVAL_GAP_MIN_MS + rng.nextInt(
                            SimulationConfig.ARRIVAL_GAP_MAX_MS - SimulationConfig.ARRIVAL_GAP_MIN_MS + 1);
                    cfg.sleep(gap);
                }
                log.log(id, EventType.ENTRY_GATE, String.format(
                        "Entry gate lets customer in (gap since previous arrival %.1fs)", gap / 1000.0));
                facility.admitCustomer(id);
                admitted++;
            }
            log.log(0, EventType.SYSTEM, "Entry gate closed - all " + admitted + " customers have arrived");
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            log.log(0, EventType.SYSTEM, "Entry gate interrupted after admitting " + admitted + " customers");
        }
    }
}
