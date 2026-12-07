# PocketLLM

**Prepare a USB drive for offline AI chat on Windows.** PocketLLM puts a model, the llama.cpp runtime and a desktop launcher in one folder. Open that folder on a compatible PC to chat in your browser using the PC's CPU and RAM.

**[Download PocketLLM for Windows x64](https://github.com/mao-debug/PocketLLM/releases/download/v0.5.1/PocketLLM-Windows.zip)** · [Release notes and SHA-256](https://github.com/mao-debug/PocketLLM/releases/tag/v0.5.1) · [Windows checks](https://github.com/mao-debug/PocketLLM/actions/workflows/windows.yml) · [Report an issue](https://github.com/mao-debug/PocketLLM/issues/new/choose)

> **v0.5.1 public preview** · Windows 10/11 x64 · .NET Framework 4.8 · CPU inference
>
> Automated Windows tests cover model downloads, generation, a chat reply after moving the folder and server shutdown. Physical USB transfer between two computers is still awaiting validation.

## Set up once, then chat offline

1. Download **PocketLLM-Windows.zip** from Releases. GitHub's **Code → Download ZIP** contains source files for developers. The compiled preview is unsigned. Compare the ZIP's SHA-256 with the release checksum before extracting it.
2. Open **PocketLLM.exe** and select **Qwen 0.5B** for your first run. Allow about 520 MB of downloads, 1 GB of free disk space and 2 GB of available RAM. These are starting estimates.
3. Click **Set up drive**, pick a trusted USB drive or local folder and confirm the destination. Setup downloads the runtime and model over the internet. No formatting is required.
4. Select a local model and click **Open chat**. Keep PocketLLM open while you chat. Use **Benchmark** when the chat is idle to measure speed on this PC.
5. Click **Stop**, close the app and safely eject the drive. On another compatible PC, open **PocketLLM.exe** from the prepared folder. Keep the executable, **Models** and **Portable** together.

<details>
<summary>Verify the ZIP in PowerShell</summary>

Run this from the download folder and compare the result with [SHA256SUMS.txt](https://github.com/mao-debug/PocketLLM/releases/download/v0.5.1/SHA256SUMS.txt). If the hashes differ, discard the download.

```powershell
Get-FileHash .\PocketLLM-Windows.zip -Algorithm SHA256
```

</details>

## Model choices

The release archive contains the launcher and documentation. Setup adds the roughly 26 MB CPU runtime plus your selected model.

| Qwen2.5 Instruct Q4_K_M | Approximate download | Starting point |
| --- | ---: | --- |
| [0.5B](https://huggingface.co/Qwen/Qwen2.5-0.5B-Instruct-GGUF) | 491 MB | First-run test and smaller fallback |
| [1.5B](https://huggingface.co/Qwen/Qwen2.5-1.5B-Instruct-GGUF) | 1.12 GB | Everyday short questions |
| [3B](https://huggingface.co/Qwen/Qwen2.5-3B-Instruct-GGUF) | 2.1 GB | More capacity on machines with spare RAM |
| Runtime only | 26 MB | Bring your own single-file GGUF |

Select a different size and repeat setup in the same destination to keep multiple models. Review each model's license. [llama.cpp b13051](https://github.com/ggml-org/llama.cpp/releases/tag/b13051) provides CPU inference and the chat UI. New downloads are checked against pinned SHA-256 hashes. Existing runtime binaries must be trusted separately.

### Bring your own model or upgrade

Choose **Runtime only** and put a compatible single-file text GGUF in **Models**, then click **Refresh**. Use exFAT or NTFS for files larger than 4 GiB. Split models and vision projectors are excluded.

If you already have a working drive, stop the server and back up the folder. Replace only **PocketLLM.exe** with the newly extracted copy, or place it beside your existing **Models** and **Portable** folders if upgrading from 0.2. Keep the models and runtime intact. Use a fresh folder to install a clean runtime.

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

## For developers

Build with `build.cmd` from a Windows checkout with the .NET Framework x64 compiler. Read the [engineering walkthrough](LEARN.md) to trace a launch, run the tests or record physical USB results. The [original command-line prototype](https://github.com/mao-debug/PocketLLM/tree/main/legacy) is archived separately.

[Contributing](https://github.com/mao-debug/PocketLLM/blob/main/CONTRIBUTING.md) · [Changes](CHANGELOG.md) · [MIT license](LICENSE)

PocketLLM uses C# and Windows Forms. The MIT license covers the launcher. Models and llama.cpp retain their own licenses.
