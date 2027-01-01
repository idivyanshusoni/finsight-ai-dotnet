# FinSight AI — 60-Day Learning Log (.NET + Azure AI)

Building an enterprise financial & compliance copilot from scratch in `.NET 10`, `Microsoft.Extensions.AI`, and Azure.

## Progress Tracker

| Day | Date | Topic | Key Takeaway | Snapshot | LinkedIn |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 01 | 2027-01-01 | LLM Internals & `IChatClient` | Weights = ROM, Context = RAM; `Temp=0.0` is non-deterministic; LLMs must never compute financial math | [day-01](../../tree/day-01) | [Post](https://lnkd.in/p/geg5VWs5) |

---

## Day 01 — LLM Internals & Provider-Agnostic `IChatClient`

**Stack:** `.NET 10`, `Microsoft.Extensions.AI`, `Google.GenAI` (`gemini-3.5-flash-lite`), .NET User Secrets

**What I Built:**
- Bootstrapped the `FinSight.Cli` console app wired against `IChatClient` (provider-agnostic abstraction).
- Added 3 empirical probes to test temperature determinism, financial arithmetic, and unseen internal policy queries.

**Observed Results & Gotchas:**
1. **Zero-code provider swap:** Migrated from a retired endpoint to `Google.GenAI` by changing only DI/client initialization—core calling logic stayed untouched.
2. **Probabilistic math failure:** For a ₹27,45,800 loan @ 9.35% over 73 months:
   - Deterministic C# EMI: **₹49,462.01**
   - LLM predicted EMI (`Temp = 0.0`): **₹47,738.93**
   - **Error:** ₹1,723.08/mo (**₹1.25L+** over tenure). Proves why business math must stay in deterministic C# tools.
3. **`Temperature = 0.0` ≠ deterministic:** Two identical runs returned different wording and risk flags due to GPU floating-point/batching variance.
4. **Abstention boundary:** The model correctly refused to fabricate internal FinSight Bank policy codes, establishing the exact boundary where RAG is required.
