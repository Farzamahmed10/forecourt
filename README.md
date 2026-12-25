# forecourt

A queue calculator and simulator for single-server and multi-server systems, built for a Modelling and Simulation course. The case study is a PSO fuel station: cars are the customers and pumps are the servers.

**Live site:** https://farzamahmed10.github.io/forecourt/

## Features

- **Calculator:** waiting time, time in system, queue length and utilization for M/M/c, M/G/c and G/G/c.
- **Simulator:** a customer-by-customer simulation, with or without preemptive priority.
- **Charts:** a Gantt chart, plus graphs of waiting time, inter-arrival time, turnaround time and queue length.
- **Simple screens:** the pages show inputs and results only. The methods are listed below and in `QueueSimulator.Core`.
- **Export:** results download as CSV.

Every arrival and service input is a mean time or the distribution's own parameters. Rates are never entered.

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
dotnet run --project QueueSimulator.Api -c Release
```

Open http://localhost:5100. Press Ctrl+C to stop.

With Docker Desktop on Windows, use `.\run.ps1` instead.

## Make the Windows app

```bash
dotnet publish QueueSimulator.Api -c Release -p:PublishProfile=Windows
```

This creates `publish/windows/forecourt.exe`, one file that needs nothing installed (64-bit Windows). Double-click it and the app opens in your browser. Close the black window to stop it.

## Run the tests

```bash
dotnet test QueueSimulator.sln
```

## Methods

| Model | Average queue length Lq |
|---|---|
| M/M/1 | ρ² / (1 − ρ) |
| M/G/1 (Pollaczek–Khinchine) | (ρ² + λ² Var(S)) / [2(1 − ρ)] |
| G/G/1 (approximation) | ρ²(1 + Cs²)(Ca² + ρ²Cs²) / [2(1 − ρ)(1 + ρ²Cs²)] |
| M/M/c (Erlang C) | P0 · aᶜ ρ / [c!(1 − ρ)²] |
| M/G/c, G/G/c (Allen–Cunneen approximation) | Lq(M/M/c) · (Ca² + Cs²) / 2 |

Here λ = 1 / mean inter-arrival time, μ = 1 / mean service time, a = λ/μ and ρ = λ/(cμ). Then Wq = Lq/λ and W = Wq + 1/μ. Results exist only when ρ < 1.

The simulator reads inter-arrival times from a Poisson lookup table and generates exponential service times with X = −mean · ln(R). Uniform, Normal and Gamma times are also available.

## Project structure

| Folder | Contents |
|---|---|
| `QueueSimulator.Core` | Formulas and simulation engine |
| `QueueSimulator.Web` | User interface (Blazor WebAssembly) |
| `QueueSimulator.Api` | Local web server |
| `QueueSimulator.Contracts` | Shared data types |
| `QueueSimulator.Tests` | Automated tests (xUnit) |

## Deployment

Each push to `main` runs the tests and publishes the site to GitHub Pages. This needs **Settings → Pages → Source** set to **GitHub Actions**.

The published site runs entirely in the browser. It has no accounts or cookies, and the values you enter are not sent anywhere.

## Credits

The calculation engine is based on [queueModelApp](https://github.com/fahad15fede/queueModelApp). The fonts (Fraunces, Geist and Caveat) are used under the SIL Open Font License.
