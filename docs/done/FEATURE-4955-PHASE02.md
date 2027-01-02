# FEATURE-4955-PHASE02 — HKDF guide and documentation

**Status:** DONE
**Run:** feature/2027-01-02-hkdf-release-310
**Plan:** `docs/plan/FEATURE-4955.md`

## Summary

The key-derivation guide now covers HKDF beside PBKDF2 and Argon2: what it is for and what it is not for, its three
methods, the four hashes with their sizes, its inputs, three samples, and its rules. The two indexes and `CLAUDE.md`
name it. No C# file changed.

## Files/modules touched

- Modified: `docs/guides/key-derivation.md`, `docs/guides/README.md`, `README.md` (*Features*), `CLAUDE.md` (*Project
  layout*)
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-4955.md`; created `docs/done/FEATURE-4955-PHASE02.md`

## Deviations & follow-ups

- No deviation from the plan.
- The guide's introduction used to say that the library "turns a low-entropy password into key material". It now
  separates the two kinds of input, a password and a secret that is already strong, because the difference decides
  which function to call.
- Two sentences of the existing notes said "both services" and "neither service": they now say "password services",
  since there are three.
- Documentation sweep: the four files above are the stale ones, and they are this phase. `RELEASENOTES.md`, the README
  callout, `SECURITY.md` and the package description belong to the release, `FEATURE-23C5`. The other guides do not
  mention key derivation.
- No pre-existing warning or failing test. No line-ending change to report.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which samples? | One call from a shared secret; one extraction and two expansions; a password through Argon2id, then HKDF | The three ways the service is used, the last being the one Enigma.PasswordManager needs | A sample per hash, which would repeat itself |
| How are the snippets checked? | A script extracts every `csharp` fence of the guide, word for word, into a class; a scratch project compiles and runs them against the built library, with implicit usings off | The guide's own text is what gets compiled, and a missing `using` fails | Reading them against the sources |
| Where does the warning about passwords go? | In the introduction, in the sample and in the notes | It is the one misuse that silently gives a weak key | The notes alone |

## Build/test evidence

- **Baseline:** recorded in `docs/done/FEATURE-4955-PHASE01.md` (0 warnings, 2085 tests).
- `dotnet build Enigma.Core.slnx -c Release --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Core.slnx -c Release`: 2283 of 2283 passed, 0 skipped. No test added: no C# changed.
- **Snippet verification.** Every snippet of the touched guide compiled without a warning and ran to its end, against
  `bin/Release/net10.0/Enigma.Core.dll`, in a scratch project that is not committed. A symbol is a namespace, a type, a
  member, an enum value or a named argument, counted once per snippet.

| File | Snippets | Symbols | Mismatches | Uncertain |
|---|---:|---:|---:|---:|
| `docs/guides/key-derivation.md` — PBKDF2 | 1 | 15 | 0 | 0 |
| `docs/guides/key-derivation.md` — Argon2 | 1 | 20 | 0 | 0 |
| `docs/guides/key-derivation.md` — HKDF: a key from a secret | 1 | 14 | 0 | 0 |
| `docs/guides/key-derivation.md` — HKDF: several keys from one secret | 1 | 13 | 0 | 0 |
| `docs/guides/key-derivation.md` — A password, then HKDF | 1 | 21 | 0 | 0 |
| **Total** | **5** | **83** | **0** | **0** |

- The figures in the guide's tables and notes are those the tests of PHASE01 assert: the size of the pseudorandom key
  per hash (`Extract_ReturnsAKeyOfTheHashSize`), the longest key (`LongestKey_IsDerived`, and one byte more refused),
  the exceptions (`HkdfArgumentTests`), and the shorter key being the beginning of the longer one.
- The README quick start is untouched. `README.md` still has four links, all absolute.
