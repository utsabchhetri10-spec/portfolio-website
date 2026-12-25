/** Kinds of events written to the console / GUI log. The label is what is printed. */
public enum EventType {
    ENTRY_GATE("ENTRY-GATE"),
    ARRIVAL("ARRIVAL"),
    WASH_QUEUE("WASH-QUEUE"), WASH_ALLOC("WASH-ALLOC"), WASH_START("WASH-START"),
    WASH_DONE("WASH-DONE"), WASH_FAIL("WASH-FAIL"), WASH_RETRY("WASH-RETRY"),
    DRY_QUEUE("DRY-QUEUE"), DRY_ALLOC("DRY-ALLOC"), DRY_START("DRY-START"), DRY_DONE("DRY-DONE"),
    PAY_QUEUE("PAY-QUEUE"), PAY_ALLOC("PAY-ALLOC"), PAY_START("PAY-START"),
    PAY_DONE("PAY-DONE"), PAY_FAIL("PAY-FAIL"), PAY_RETRY("PAY-RETRY"),
    EXIT("EXIT-GATE"),
    OWNER_CALL("OWNER-CALL"), OWNER("OWNER"),
    SYSTEM("SYSTEM");

    private final String label;

    EventType(String label) {
        this.label = label;
    }

    public String getLabel() {
        return label;
    }
}
