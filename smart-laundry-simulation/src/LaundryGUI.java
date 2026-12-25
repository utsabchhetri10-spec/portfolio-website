import javax.swing.BorderFactory;
import javax.swing.JButton;
import javax.swing.JFrame;
import javax.swing.JLabel;
import javax.swing.JPanel;
import javax.swing.JScrollPane;
import javax.swing.JTextArea;
import javax.swing.SwingConstants;
import javax.swing.SwingUtilities;
import javax.swing.Timer;
import java.awt.BorderLayout;
import java.awt.Color;
import java.awt.Dimension;
import java.awt.FlowLayout;
import java.awt.Font;
import java.awt.GridLayout;
import java.util.ArrayList;
import java.util.List;

/**
 * Bonus 2: Swing visualisation of the laundromat.
 *
 * <p>Thread safety: Swing components may only be changed on the Event Dispatch Thread (EDT).
 * Simulation threads NEVER touch components. They only (a) post log lines with
 * {@code SwingUtilities.invokeLater}, and (b) change volatile fields that a 100 ms
 * {@code javax.swing.Timer} reads on the EDT. The simulation itself runs in its own
 * "Simulation-Controller" thread, so the window never freezes.</p>
 */
public class LaundryGUI extends JPanel {

    private static final Color C_AVAILABLE = new Color(0x2E, 0xA0, 0x43);   // green
    private static final Color C_OCCUPIED = new Color(0x1F, 0x6F, 0xEB);    // blue
    private static final Color C_FAILED = new Color(0xCF, 0x22, 0x2E);      // red
    private static final Color C_OUT = new Color(0x6E, 0x76, 0x81);         // grey
    private static final Color C_WAITING = new Color(0xD9, 0x8E, 0x04);     // amber

    private final SimulationConfig baseConfig;
    private volatile LaundryFacility facility;
    private Thread controller;
    private Timer refreshTimer;

    private final List<UnitTile> washerTiles = new ArrayList<>();
    private final List<UnitTile> dryerTiles = new ArrayList<>();
    private final List<UnitTile> kioskTiles = new ArrayList<>();

    private final JLabel arrivedLabel = new JLabel("Arrived: 0");
    private final JLabel servedLabel = new JLabel("Served: 0");
    private final JLabel failureLabel = new JLabel("Failures - washers: 0, kiosks: 0");
    private final JLabel timeLabel = new JLabel("Time: 0.0 s");
    private final JLabel washQueueLabel = queueLabel();
    private final JLabel dryQueueLabel = queueLabel();
    private final JLabel payQueueLabel = queueLabel();
    private final JLabel ownerBanner = new JLabel(" ", SwingConstants.CENTER);
    private final JTextArea logArea = new JTextArea(10, 80);
    private final JButton normalButton = new JButton("Start NORMAL scenario");
    private final JButton congestedButton = new JButton("Start CONGESTED scenario");
    private final JButton stopButton = new JButton("Stop");

    /** Creates the window that hosts the GUI panel (called on the EDT from Main). */
    public static JFrame createWindow(SimulationConfig config) {
        JFrame frame = new JFrame("Smart Laundry Facility Simulation");
        frame.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        frame.setContentPane(new LaundryGUI(config));
        frame.pack();
        frame.setLocationRelativeTo(null);
        return frame;
    }

    public LaundryGUI(SimulationConfig baseConfig) {
        this.baseConfig = baseConfig;
        setLayout(new BorderLayout(6, 6));

        add(buildTop(), BorderLayout.NORTH);
        add(buildCenter(), BorderLayout.CENTER);
        logArea.setEditable(false);
        logArea.setFont(new Font(Font.MONOSPACED, Font.PLAIN, 11));
        add(new JScrollPane(logArea), BorderLayout.SOUTH);

        normalButton.addActionListener(e -> startSimulation(false));
        congestedButton.addActionListener(e -> startSimulation(true));
        stopButton.addActionListener(e -> {
            Thread c = controller;
            if (c != null) c.interrupt();
        });
        stopButton.setEnabled(false);

        refreshTimer = new Timer(100, e -> refresh());   // runs on the EDT
        setPreferredSize(new Dimension(1000, 700));
    }

    // ------------------------------------------------------------ layout
    private JPanel buildTop() {
        JPanel top = new JPanel(new BorderLayout(4, 4));
        JPanel buttons = new JPanel(new FlowLayout(FlowLayout.LEFT));
        buttons.add(normalButton);
        buttons.add(congestedButton);
        buttons.add(stopButton);
        buttons.add(legend());
        JPanel stats = new JPanel(new FlowLayout(FlowLayout.LEFT, 18, 2));
        for (JLabel l : new JLabel[]{arrivedLabel, servedLabel, failureLabel, timeLabel}) {
            l.setFont(l.getFont().deriveFont(Font.BOLD, 13f));
            stats.add(l);
        }
        ownerBanner.setOpaque(true);
        ownerBanner.setFont(ownerBanner.getFont().deriveFont(Font.BOLD, 15f));
        ownerBanner.setPreferredSize(new Dimension(100, 28));
        JPanel north = new JPanel(new GridLayout(2, 1));
        north.add(buttons);
        north.add(stats);
        top.add(north, BorderLayout.NORTH);
        top.add(ownerBanner, BorderLayout.SOUTH);
        return top;
    }

    private JPanel legend() {
        JPanel p = new JPanel(new FlowLayout(FlowLayout.LEFT, 6, 0));
        p.add(chip("Available", C_AVAILABLE));
        p.add(chip("Occupied", C_OCCUPIED));
        p.add(chip("Failed", C_FAILED));
        p.add(chip("Out of service", C_OUT));
        p.add(chip("Waiting", C_WAITING));
        return p;
    }

    private static JLabel chip(String text, Color c) {
        JLabel l = new JLabel(" " + text + " ", SwingConstants.CENTER);
        l.setOpaque(true);
        l.setBackground(c);
        l.setForeground(Color.WHITE);
        return l;
    }

    private static JLabel queueLabel() {
        JLabel l = new JLabel("Waiting: 0", SwingConstants.CENTER);
        l.setOpaque(true);
        l.setForeground(Color.WHITE);
        l.setBackground(C_OUT);
        l.setFont(l.getFont().deriveFont(Font.BOLD, 13f));
        return l;
    }

    private JPanel buildCenter() {
        JPanel center = new JPanel(new GridLayout(1, 3, 8, 8));
        center.add(section("Washing machines (6)", washerTiles, SimulationConfig.WASHING_MACHINES, 3, washQueueLabel));
        center.add(section("Dryers (4)", dryerTiles, SimulationConfig.DRYERS, 2, dryQueueLabel));
        center.add(section("Payment kiosks (2)", kioskTiles, SimulationConfig.PAYMENT_KIOSKS, 1, payQueueLabel));
        return center;
    }

    private JPanel section(String title, List<UnitTile> tiles, int count, int columns, JLabel queue) {
        JPanel panel = new JPanel(new BorderLayout(4, 4));
        panel.setBorder(BorderFactory.createTitledBorder(title));
        JPanel grid = new JPanel(new GridLayout(0, columns, 6, 6));
        for (int i = 0; i < count; i++) {
            UnitTile t = new UnitTile();
            tiles.add(t);
            grid.add(t);
        }
        panel.add(grid, BorderLayout.CENTER);
        panel.add(queue, BorderLayout.SOUTH);
        return panel;
    }

    // ------------------------------------------------------------ control (EDT)
    private void startSimulation(boolean congested) {
        if (controller != null && controller.isAlive()) {
            return;
        }
        final LaundryFacility f = new LaundryFacility(baseConfig.withCongested(congested));
        f.getLogger().addListener(this::onEvent);       // may be called from any thread
        logArea.setText("");
        ownerBanner.setText(" ");
        ownerBanner.setBackground(null);
        facility = f;
        normalButton.setEnabled(false);
        congestedButton.setEnabled(false);
        stopButton.setEnabled(true);
        refreshTimer.start();
        controller = new Thread(() -> {
            f.runSimulation();                           // blocks in this thread, NOT the EDT
            SwingUtilities.invokeLater(this::onFinished);
        }, "Simulation-Controller");
        controller.start();
    }

    private void onFinished() {
        refresh();
        refreshTimer.stop();
        normalButton.setEnabled(true);
        congestedButton.setEnabled(true);
        stopButton.setEnabled(false);
    }

    /** Receives events from simulation threads; hands the work to the EDT. */
    private void onEvent(SimEvent event) {
        SwingUtilities.invokeLater(() -> {
            logArea.append(event.format() + "\n");
            logArea.setCaretPosition(logArea.getDocument().getLength());
            if (event.type() == EventType.OWNER_CALL) {
                ownerBanner.setBackground(C_FAILED);
                ownerBanner.setForeground(Color.WHITE);
                ownerBanner.setText("OWNER CALLED! " + event.message().replace("*", "").trim());
            } else if (event.type() == EventType.OWNER) {
                ownerBanner.setBackground(C_WAITING);
                ownerBanner.setForeground(Color.WHITE);
                ownerBanner.setText("OWNER: " + event.message());
            }
        });
    }

    /** Runs every 100 ms on the EDT. Only READS volatile/atomic values from the simulation. */
    private void refresh() {
        LaundryFacility f = facility;
        if (f == null) {
            return;
        }
        show(washerTiles, f.getWashers().getUnits());
        show(dryerTiles, f.getDryers().getUnits());
        show(kioskTiles, f.getKiosks().getUnits());
        Statistics s = f.getStatistics();
        arrivedLabel.setText("Arrived: " + s.getCustomersArrived() + " / " + f.getConfig().customers);
        servedLabel.setText("Served: " + s.getCustomersServed() + " / " + f.getConfig().customers);
        failureLabel.setText("Failures - washers: " + s.getWashFailures() + ", kiosks: " + s.getKioskFailures());
        timeLabel.setText(String.format("Time: %.1f s", f.elapsedSimulatedMs() / 1000.0));
        setQueue(washQueueLabel, "Waiting for a washer", f.getWashers().getWaiting());
        setQueue(dryQueueLabel, "Waiting for a dryer", f.getDryers().getWaiting());
        setQueue(payQueueLabel, "Waiting to pay", f.getKiosks().getWaiting());
    }

    private static void setQueue(JLabel label, String text, int n) {
        label.setText(text + ": " + n);
        label.setBackground(n > 0 ? C_WAITING : C_OUT);
    }

    private static void show(List<UnitTile> tiles, List<? extends LaundryResource> units) {
        for (int i = 0; i < tiles.size() && i < units.size(); i++) {
            tiles.get(i).show(units.get(i));
        }
    }

    // ------------------------------------------------------------ one coloured box per machine
    private static class UnitTile extends JPanel {
        private final JLabel name = new JLabel(" ", SwingConstants.CENTER);
        private final JLabel status = new JLabel("Idle", SwingConstants.CENTER);

        UnitTile() {
            setLayout(new GridLayout(2, 1));
            setPreferredSize(new Dimension(130, 70));
            name.setForeground(Color.WHITE);
            status.setForeground(Color.WHITE);
            name.setFont(name.getFont().deriveFont(Font.BOLD, 13f));
            add(name);
            add(status);
            setBackground(C_AVAILABLE);
        }

        void show(LaundryResource r) {
            name.setText(r.getName());
            switch (r.getState()) {
                case AVAILABLE:
                    setBackground(C_AVAILABLE);
                    status.setText("Available");
                    break;
                case OCCUPIED:
                    setBackground(C_OCCUPIED);
                    status.setText("Customer " + r.getCurrentCustomerId());
                    break;
                case FAILED:
                    setBackground(C_FAILED);
                    status.setText("FAILED");
                    break;
                default:
                    setBackground(C_OUT);
                    status.setText("Out of service");
                    break;
            }
        }
    }
}
