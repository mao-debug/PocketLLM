# PocketLLM

**Carry a local AI chat setup on a USB drive.** Pick a GGUF model on a Windows PC and PocketLLM starts [llama.cpp](https://github.com/ggml-org/llama.cpp) and opens its chat interface in your browser. Once the drive is prepared you can chat offline without LM Studio or a cloud account.

[Windows downloads](https://github.com/mao-debug/PocketLLM/releases) · [Source ZIP](https://github.com/mao-debug/PocketLLM/archive/refs/heads/main.zip) · [Report a problem](https://github.com/mao-debug/PocketLLM/issues/new)

**0.2.0 · Windows preview** | Bring your own runtime and weights. The launcher contains no model, browser extension or installer.

## First run

1. Download **PocketLLM-Windows.zip** from Releases or use the source ZIP. Extract it before running anything. Keep the scripts, Models and Portable together. A local folder works too. For models over 4 GiB use exFAT or NTFS.
2. Get the **Windows x64 CPU** ZIP from [official llama.cpp releases](https://github.com/ggml-org/llama.cpp/releases). Use a recent build supporting `--offline` and `--cors-origins` (tested for argument compatibility with b13051). Extract the whole archive into Portable. Check that `Portable\llama-server.exe` sits beside its DLLs.
3. Copy a compatible single-file text model into Models. For a small first download, try [Qwen2.5 0.5B Instruct GGUF](https://huggingface.co/Qwen/Qwen2.5-0.5B-Instruct-GGUF/tree/main) and choose a Q4_K_M file. Review the publisher's terms. Subfolders and spaces work.
4. Double-click **PocketLLM.bat**. With one file the launcher proceeds automatically. With several, enter a number or Q to quit. Keep the terminal open. If the tab does not appear, use the URL printed after loading.
5. Ask a question. To stop, press **Ctrl+C** in the terminal and confirm if prompted. Wait for llama-server to exit before ejecting. Closing a tab alone leaves the server running.

**Already using the original launchers?** Copy all three BAT files **and PocketLLM.ps1** into your existing OfflineAI folder. Keep your original Models and Portable folders. Start-LFM and Start-Qwen filter filenames beginning with LFM2.5-8B-A1B and Qwen3.5-9B respectively.

## What runs where

| Component | Responsibility |
| --- | --- |
| BAT shortcuts | Resolve the USB path and start PowerShell 7 when installed in its standard location, otherwise Windows PowerShell. |
| PocketLLM.ps1 | Find candidates, prompt for a choice, check the GGUF signature and ask Windows for a free loopback port. |
| llama-server | Load weights on the host PC, run inference and serve the web UI. The launcher polls /health until HTTP 200 or a five-minute timeout. |

The original prototype failed when port 8080 was unavailable. Windows now chooses a port each run. There is a short gap between releasing the test socket and starting the server. Relaunch if binding fails.

The 4,096-token context meter shows conversation capacity. Start a new chat when the context fills. There is no message quota. Up to four CPU threads are requested. Speed depends on the host, and weights need RAM plus working space.

## Troubleshooting

- **Script blocked** — Review the source. On a personal PC with RemoteSigned, check the trusted ZIP's Properties for Unblock before extracting. Follow local policy on managed machines. The launcher makes no policy changes.
- **No models** — Check the extension. Split weights and projection files are excluded. A valid header alone cannot prove model compatibility.
- **Unknown option or missing DLL** — Update the full CPU runtime in Portable. Avoid mixing builds.
- **Slow loading or early exit** — Try a smaller model, close memory-heavy applications and read the first server error. After five minutes the browser check stops but the server may continue loading.

## Privacy and scope

Use a trusted PC with permission. The server binds to 127.0.0.1 and limits browser origins to its own URL. It has no API key. Other local software may access it. Browser data can remain on the host. PocketLLM collects no usage telemetry. Avoid sensitive chats on shared computers.

## Testing and contributing

Run `PocketLLM.bat -Check` from Command Prompt to list candidates and test port allocation without launching a server. The Windows workflow exercises all shortcuts in an extracted folder with spaces and placeholder files. For a real smoke test, disconnect from the network, ask a question, stop the process and verify the URL stops responding.

The original LFM launcher produced a reply on one Windows laptop. This preview needs broader end-to-end testing. Report Windows version, runtime build, model filename and redacted error output in an issue. Do not include private chats. Small pull requests with a reproduction and test are welcome.

Next up are hardware-aware defaults and memory estimates. [MIT](LICENSE) covers the launcher. Third-party components retain their own licenses.
