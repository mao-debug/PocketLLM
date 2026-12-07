# Contributing to PocketLLM

Start with the [engineering walkthrough](LEARN.md). For bugs, include the release, Windows version, model filename, setup step and redacted error. Please leave out private paths, prompts, chat history and device identifiers.

For a change, fork the repository, branch from main and keep each pull request focused. Build with `build.cmd` and run the offline tests in LEARN.md. Include the behavior you changed, the test you ran and any hardware you could not check. Avoid committing model files, runtime binaries or personal data.

Windows CI builds and checks the extracted application on pull requests. Trusted branch runs also perform real inference. Physical drive reports are welcome, especially tests where Windows assigns a different drive letter.
