# Follow one launch through PocketLLM

Read in this order. Before opening each method, predict its input, output and failure case. Think of the browser as the display, the launcher as the controller and llama.cpp as the component doing the computation.

## 1. From a double-click to a model choice

[App.cs](src/App.cs) starts a Windows Forms event loop. [Window.cs](src/Window.cs) registers button handlers. Follow Reload into [Engine.cs](src/Engine.cs). Kit.List searches relative to the application folder so the same layout works under a different drive letter. Kit.Ram calls Windows GlobalMemoryStatusEx. The second number in its result is available physical memory, which changes as applications open and close.

**Predict** — Your USB holds 1, 3 and 6 GiB weights. The computer has 5 GiB available. Which model wins?

Kit.Need estimates 1.2 times file size plus 1 GiB. The budgets are 2.2, 4.6 and 8.2 GiB. The larger-fit setting picks 3 GiB, and speed preference picks 1 GiB. With only 0.4 GiB spare, the 3 GiB choice gets 2,048 tokens. File size alone cannot tell you the memory used by the attention cache or which model is fastest.

## 2. Follow the files

Window.Setup chooses a destination. Kit.Setup stages a download, checks SHA-256 and installs verified files. The digest checks that bytes match the pinned copy. It cannot tell you whether an answer is correct. The setup runs on a worker thread so Windows can repaint the form. Say marshals status updates back to the UI thread.

**Predict** — What happens on a second setup? The installer rechecks the selected model and reuses an existing runtime. This saves bandwidth but assumes the existing executable is trusted.

## 3. Follow the request

Window.Launch checks memory again. Session.FreePort requests port zero on 127.0.0.1. Windows assigns a number. The test socket closes, then Session.Start asks the server to bind that number. The original fixed port 8080 failed when it was unavailable. A small race remains between releasing and rebinding the port.

Session.Start waits for /health instead of assuming a process is ready as soon as it starts. Open chat launches the browser only after a successful response. Session.Bench posts a fixed prompt to /completion. The local model reads the prompt, then generates output sequentially. A short test is noisy. Compare the same model and same prompt three times before drawing conclusions.

**Predict** — Does closing the tab free memory? The server is a separate process. Stop calls Dispose to terminate the process the launcher started. Unplugging a drive during inference can interrupt memory-mapped reads.

## 4. Verify the claims

[Tests.cs](src/Tests.cs) uses disposable folders, synthetic file sizes and real downloads. In PowerShell after building, run these separately.

~~~powershell
.\build.cmd
.\PocketLLM.exe --test | Out-Host
.\PocketLLM.exe --test ui | Out-Host
.\PocketLLM.exe --test online | Out-Host
~~~

The online test downloads approximately 520 MB. Setting POCKET_FULL to 1 adds the larger models and takes approximately 3.8 GB total. Use [Actions](https://github.com/mao-debug/PocketLLM/actions) to read the runs without downloading weights. Check the server shutdown test as well as the chat response. The UI smoke test opens and closes the form. It does not click through every dialog.

## First physical test

Use a spare folder on a real USB. Keep the working setup intact. Prepare 0.5B, ask a question and run Benchmark. Stop, close and safely eject. On another authorized Windows x64 PC with no network, open the USB copy, ask a different question and run Benchmark. Record the results below. Do not record device identifiers or private chats.

| PC | Drive letter | Available RAM | Model | Load seconds | Generation tok/s | Peak GiB | Offline reply | Clean eject |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| A | | | | | | | | |
| B | | | | | | | | |

## First change to own

In a separate branch change the context headroom rule from 2 GiB to 3 GiB. Write a boundary test where spare memory is 2.5 GiB. Predict which result changes, run the test, then explain the tradeoff between memory safety and longer conversations. This is a useful interview exercise because you can defend the decision with a test.

**Explain it back** — Which code did the project add? Which code does llama.cpp provide? Why might a model that fits still be slow? What evidence would you collect before recommending it to someone else?
