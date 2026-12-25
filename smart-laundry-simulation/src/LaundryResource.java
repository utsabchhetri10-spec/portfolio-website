/**
 * Common base class of every physical unit (washer, dryer, kiosk).
 *
 * <p>A unit is only ever changed by the ONE customer thread that currently holds it
 * (or by the owner thread while the unit is out of service and nobody holds it).
 * The fields are volatile so that the GUI thread, which only reads them, always sees
 * the latest value.</p>
 */
public abstract class LaundryResource {

    private final int id;
    private final String name;
    private volatile ResourceState state = ResourceState.AVAILABLE;
    private volatile int currentCustomerId = 0;

    protected LaundryResource(int id, String name) {
        this.id = id;
        this.name = name;
    }

    public int getId() { return id; }
    public String getName() { return name; }
    public ResourceState getState() { return state; }
    public int getCurrentCustomerId() { return currentCustomerId; }

    void markOccupied(int customerId) {
        this.currentCustomerId = customerId;
        this.state = ResourceState.OCCUPIED;
    }

    /** Called by the customer who is using the unit when it breaks down. */
    public void markFailed() {
        this.state = ResourceState.FAILED;
    }

    void markAvailable() {
        this.currentCustomerId = 0;
        this.state = ResourceState.AVAILABLE;
    }

    void markOutOfService() {
        this.currentCustomerId = 0;
        this.state = ResourceState.OUT_OF_SERVICE;
    }

    @Override
    public String toString() {
        return name + "[" + state + "]";
    }
}
