# Local .NET RAG Chatbot (`phi3:mini` + `nomic-embed-text` + ChromaDB)

A 100% local .NET RAG chatbot using Ollama (`phi3:mini` & `nomic-embed-text`) and ChromaDB to index and chat with custom text descriptions—with zero cloud dependencies or API costs.

---

## Tech Stack

* **Runtime:** .NET 8 / C#
* **NuGet Packages:** `OllamaSharp`, `Microsoft.Extensions.AI`, `ChromaDotNet.Client`
* **Chat LLM:** Ollama `phi3:mini`
* **Embedding Model:** Ollama `nomic-embed-text` (768 dimensions)
* **Vector Database:** ChromaDB (`http://localhost:8000`)

---

## 1. Prerequisites & Model Setup

Install the [.NET 8 SDK](https://microsoft.com), [Ollama](https://ollama.com), and [ChromaDB](https://trychroma.com) (`pip install chromadb` or Docker), then pull the models:

```bash
ollama pull phi3:mini
ollama pull nomic-embed-text
```

---

## 2. Project Creation & NuGet Packages

```bash
dotnet new console -n LocalRagChat
cd LocalRagChat
dotnet add package OllamaSharp
dotnet add package Microsoft.Extensions.AI
dotnet add package ChromaDotNet.Client
```

---



## 3. Commands to Run Everything

**Terminal 1 — Start ChromaDB:**
```bash
chroma run --port 8000
```

**Terminal 2 — Start Ollama (if not already running in background):**
```bash
ollama serve
```

**Terminal 3 — Run the .NET Chatbot:**
```bash
dotnet run
```


---

## License

MIT License
