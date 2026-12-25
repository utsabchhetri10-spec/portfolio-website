import javax.swing.SwingUtilities;

/**
 * Entry point.
 *
 * <pre>
 *   java -cp out Main normal      (default) normal scenario in the console
 *   java -cp out Main congested   bonus 1: both kiosks out of service, owner called
 *   java -cp out Main gui         bonus 2: Swing window (start either scenario from buttons)
 * Options (all optional): --customers=50 --fail-rate=0.05 --seed=123 --max-runtime=240
 *                         --owner-threshold=30 --owner-delay=5 --scale=1.0
 * </pre>
 */
public class Main {

    public static void main(String[] args) {
        String mode = "normal";
        for (String arg : args) {
            if (!arg.startsWith("--")) {
                mode = arg.toLowerCase();
                break;
            }
        }

        SimulationConfig base;
        try {
            base = SimulationConfig.fromArgs(args);
        } catch (IllegalArgumentException e) {
            System.err.println("Invalid option: " + e.getMessage());
            System.exit(2);
            return;
        }

        switch (mode) {
            case "normal":
                new LaundryFacility(base.withCongested(false)).runSimulation();
                break;
            case "congested":
                new LaundryFacility(base.withCongested(true)).runSimulation();
                break;
            case "gui":
                SwingUtilities.invokeLater(() -> LaundryGUI.createWindow(base).setVisible(true));
                break;
            default:
                System.err.println("Unknown mode '" + mode + "'. Use: normal | congested | gui");
                System.exit(2);
        }
    }
}
