# Smart Laundry Facility Simulation

A multithreaded Java simulation of a laundry facility, built for the **Concurrent Programming (CT074-3-2-CCP)** module of my BSc (Hons) IT degree at Asia Pacific University (APU).

## The problem
50 customers, each running as its own thread, arrive 0 to 3 seconds apart. Each one washes (4 to 6 s), dries (3 to 5 s), pays (1 to 2 s) and leaves. The facility has **6 washers, 4 dryers and 2 payment kiosks**. Washers and kiosks fail 5% of the time and the customer retries.

Bonus scenario: both kiosks are out of service until the owner is called, which happens when 30 customers are waiting.

## How it works
- One generic `ResourcePool` serves washers, dryers and kiosks, built on `Semaphore` and `ReentrantLock`
- Shared statistics use `AtomicInteger`, `AtomicLong` and `LongAdder`, so no updates are lost
- Customers hold one resource at a time, so deadlock cannot happen
- `finally` blocks always return machines, and a watchdog interrupts stuck threads
- Swing GUI to run and watch either scenario

## Test results (from my report)
- Normal run: 50 of 50 customers served in 79.2 s, and no resource was ever over-used
- Congested run: 50 of 50 served in 101.3 s, with the owner called at 30 waiting customers

## Run it
```bash
javac -d out src/*.java
java -cp out Main normal      # normal scenario in the console
java -cp out Main congested   # kiosks out of service, owner called
java -cp out Main gui         # Swing window
```
Options: `--customers=50 --fail-rate=0.05 --seed=123 --scale=1.0`

## Demo
Add your demo video link here after uploading it to YouTube as an unlisted video.

The slides in the `docs` folder explain the design.
