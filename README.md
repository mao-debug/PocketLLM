# PocketLLM

**Build a portable AI drive on Windows.** Choose a model, pick a folder, then take the folder to another compatible PC. The drive carries the files. The computer runs the model.

[Download Windows preview](https://github.com/mao-debug/PocketLLM/releases/download/v0.5.0/PocketLLM-Windows.zip) · [Releases and checksums](https://github.com/mao-debug/PocketLLM/releases) · [How it works](LEARN.md) · [Windows tests](https://github.com/mao-debug/PocketLLM/actions) · [Report a bug](https://github.com/mao-debug/PocketLLM/issues/new)

## First chat

1. Use Windows 10/11 x64 with .NET Framework 4.8, a browser and a trusted writable folder or USB. Start with 1 GB of free disk space and at least 2 GB of available RAM for the smallest model. The app is an unsigned preview. Check the ZIP against SHA256SUMS.txt before running it. Follow your device policy.
2. Extract **PocketLLM-Windows.zip**. Open **PocketLLM.exe**. Choose **Qwen 0.5B** for a quick first test.
3. Click **Set up drive**. Select the USB drive or a local folder, read the destination and confirm. A new PocketLLM subfolder is created when needed. No formatting is required. Setup needs internet and can take several minutes.
4. Select your model and click **Open chat**. Keep PocketLLM open. Ask a question in the browser. Click **Benchmark** while chat is idle to measure that PC.
5. Click **Stop**, close the application and eject the drive safely. On the next trusted Windows PC, open PocketLLM.exe from the prepared folder. Chat works offline. The browser tab alone cannot stop the server.

## Choose a download

| Qwen2.5 Instruct Q4_K_M | Approximate download | Starting point |
| --- | ---: | --- |
| [0.5B](https://huggingface.co/Qwen/Qwen2.5-0.5B-Instruct-GGUF) | 491 MB | First-run test and smaller fallback |
| [1.5B](https://huggingface.co/Qwen/Qwen2.5-1.5B-Instruct-GGUF) | 1.12 GB | Everyday short questions |
| [3B](https://huggingface.co/Qwen/Qwen2.5-3B-Instruct-GGUF) | 2.1 GB | More capacity on machines with spare RAM |
| Runtime only | 26 MB | Bring your own single-file GGUF |

Select a different size and repeat setup in the same destination to keep multiple models. Review each model's license. [llama.cpp b13051](https://github.com/ggml-org/llama.cpp/releases/tag/b13051) provides CPU inference and the chat UI. New downloads are checked against pinned SHA-256 hashes. Existing runtime binaries must be trusted separately.

**Upgrading from 0.2** — Copy PocketLLM.exe beside your existing Models and Portable folders. Back up the drive first. Leave earlier scripts and weights intact. For a clean runtime use a fresh destination. Copy your own single-file text GGUF into Models, then press Refresh. Use exFAT or NTFS for files larger than 4 GiB.

## What the app decides

- **Startup** reads physical RAM and logical processor count. Graphics adapter names are informational. The CPU build uses half the logical processors, capped at eight threads.
- **Selection** uses file size plus 20% and 1 GiB headroom. Choose the largest estimated fit or smallest candidate. If available RAM drops, PocketLLM offers a smaller fit and asks before switching. Estimates cannot guarantee speed or successful loading.
- **Chat** requests 2,048 or 4,096 tokens based on headroom. The context meter is per conversation. There is no subscription or message counter.
- **Benchmark** sends a fixed local prompt and requests 16 tokens. It reports generation speed, prompt processing speed and the server's peak working set. Results vary by processor and competing workloads. No usage telemetry is collected.

## Troubleshooting

| Symptom | Try this |
| --- | --- |
| No models appear | Check the selected folder, use Refresh and avoid split models, projectors and incomplete downloads. |
| Hash mismatch | Stop and check the source. Use a new folder if an existing file differs. A pinned release may have changed. |
| Setup fails midway | Check free space and internet access. Retry in a fresh folder if Portable contains a partial runtime. |
| Low memory | Close other applications and refresh. Prefer the smallest model. The override can cause paging and stalls. |
| Server fails | Check that the runtime DLLs are together, try the verified starter model and relaunch if a port was taken. |
| Browser stays closed | Open the local address shown in the status line. Use Reopen chat while the server runs. |

**Privacy** — Use trusted computers and folders only. The server listens on loopback with a same-origin browser policy and no API key. Local software can still reach it. Browser data can remain on the host. Chat history does not travel with the drive. No encryption or guaranteed cleanup is provided. Use Stop before removal.

## Development

Run `build.cmd` in a Windows checkout with the .NET Framework x64 compiler. The source ZIP requires compilation. The release ZIP contains the compiled application. The original PowerShell shortcuts remain in source for reference and do not provide the desktop features.

See [the code walkthrough](LEARN.md) for tests, tradeoffs and a physical validation checklist. Open an issue with Windows version, model filename, runtime version and redacted error output. Do not include private paths or conversations. Small focused pull requests with tests are welcome.

[MIT](LICENSE) covers PocketLLM. External binaries and models retain their own terms. GPU acceleration, encrypted history and macOS/Linux support are future work.
