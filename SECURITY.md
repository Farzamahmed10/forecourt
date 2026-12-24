# Security

## Report a problem

Please do not open a public issue. Use **Security → Report a vulnerability** in this repository, and say what you did and what happened.

Only the latest version on `main` is supported.

## How the project is protected

- The published site is static files. It has no accounts, database or cookies, and the values you enter stay in the browser.
- A Content-Security-Policy lets the page load only its own files.
- The local server answers only on this computer, limits request size and rate, and never shows internal error details.
- Every change is built, tested and scanned with CodeQL. GitHub Actions are pinned to exact commits and get the least access they need.
- Packages come only from nuget.org, and a known vulnerability in one stops the build.
