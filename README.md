# PocketLLM

**Run a local chat model from a USB drive on Windows.** Bring your own GGUF file and a compatible [llama.cpp](https://github.com/ggml-org/llama.cpp) build. Double-click a launcher and wait for the chat page to open. Once prepared, the drive can work offline without LM Studio.

[Download the launchers](https://github.com/mao-debug/PocketLLM/archive/refs/heads/main.zip) · [How it works](#how-it-works) · [Test the launcher](#test-the-launcher)

## Set up the drive

1. Extract the project ZIP. Copy both BAT files into a folder named `OfflineAI` on your USB. Use a drive that supports files above 4 GiB, such as exFAT or NTFS.
2. Download a compatible Windows x64 CPU build from [llama.cpp releases](https://github.com/ggml-org/llama.cpp/releases). Extract the executable and its companion DLLs together so the server sits at `OfflineAI\Portable\llama-server.exe`.
3. Create `OfflineAI\Models` and copy **one** matching text model into it. Subfolders work. Keep only one match per launcher because the last match wins.

| Double-click | Example filename |
| --- | --- |
| [Start-LFM.bat](Start-LFM.bat) | [LFM2.5-8B-A1B-Abliterated-Q4_K_M.gguf](https://huggingface.co/PocketAiHub/LFM2.5-8B-A1B-Abliterated/tree/main) |
| [Start-Qwen.bat](Start-Qwen.bat) | [Qwen3.5-9B-abliterated-Q4_K_M.gguf](https://huggingface.co/lukey03/Qwen3.5-9B-abliterated-GGUF/tree/main) |

4. Run one launcher on a trusted Windows PC with Windows PowerShell, a browser and enough free RAM for the model plus working memory. Leave the terminal open. If the browser stays closed, open the URL printed in that window after the server is ready.
5. Press **Ctrl+C** in the terminal, confirm termination if prompted, and wait for the server to exit before ejecting the drive. Closing the browser alone leaves the server running.

## How it works

The first prototype always used port 8080. When Windows refused that address, the server exited before loading the model. Both scripts now ask Windows to choose a port each time.

| Code | Purpose |
| --- | --- |
| `cd /d "%~dp0"` | Start in the script's own directory even when the USB drive letter changes. |
| `for /r` | Search Models recursively for the selected family and Q4_K_M filename pattern. |
| `TcpListener` on port 0 | Ask Windows for an available loopback port, read its number and release it. |
| `llama-server.exe` | Run inference on the host computer with four threads and a 4,096-token context. |
| `/health` | A background PowerShell process checks readiness up to 120 times and opens the browser on HTTP 200. |

The server and chat interface come from llama.cpp. PocketLLM handles startup. The context meter tracks how much of the current conversation fits in memory. Start a new chat when it fills. There is no message quota.

## Test the launcher

In Command Prompt, run these from the project directory. An empty file with the matching name in a disposable test folder is sufficient for these checks. Never use a placeholder for inference.

```bat
Start-LFM.bat check
Start-LFM.bat portcheck
Start-Qwen.bat check
Start-Qwen.bat portcheck
```

Expect a matching path and a selected port for each family. These checks skip server startup and do not validate weights. For an end-to-end test, launch with real weights, ask a short question offline, stop the server and verify that the printed address stops responding.

**Prototype status** — LFM produced a reply on one Windows laptop. Both scripts passed filename discovery and port selection checks. Qwen inference and broader hardware compatibility remain unverified.

## Troubleshooting and privacy

- **Model missing** — Check the filename pattern, extension and folder placement. A GGUF file is data. Open the BAT file.
- **Missing DLL** — Extract the complete runtime package again and check that it matches your CPU.
- **Bind error** — Relaunch. A different process can claim the selected port before the server binds. The helper can keep polling after startup fails.
- **Slow replies** — Close other heavy applications. The USB stores the files while the host supplies memory and compute.
- **Shared machines** — The server listens on 127.0.0.1 without an API key. Local programs and potentially browser pages can access it. Use trusted devices, close unrelated sites and avoid sensitive prompts. Browser history and chat data may remain on the host.

## Roadmap and contributions

Next steps are a model picker, duplicate detection, memory checks and tighter coordination between server startup and shutdown. A native C++ launcher is planned. To report a problem, [open an issue](https://github.com/mao-debug/PocketLLM/issues/new) with your Windows version, llama.cpp build, model filename and redacted error output. Leave out chats and personal paths.

The [MIT license](LICENSE) covers the launcher code. Downloaded runtimes and model weights retain their own licenses.
