# FEATURE-3135 — NuGet packaging scripts

**Status:** DONE
**Type:** FEATURE
**Branch:** `feature/feature-3135-pack-scripts`
**Run:** feature/2026-12-31-pack-scripts

## Objective

One command, on Linux, macOS or Windows, that cleans the repository and writes the NuGet package of Enigma.Core to
`artifacts/` at its root, as Enigma.DataEncryption does.

## Context & constraints

- Model: `packaging/pack.sh`, `pack.ps1` and `pack.bat` of Enigma.DataEncryption (its `FEATURE-CC90`), themselves the
  Enigma.Icons scripts reduced to one library. This repository also has a single packable library.
- `git clean -dxf` deletes every file git does not track, new files not yet added included. Whatever can be checked is
  checked before it runs.
- `.gitattributes` checks `.sh` and `.ps1` out as LF and `.bat` as CRLF. `artifacts/` is ignored.
- Windows PowerShell 5.1 reads a script without a byte-order mark as ANSI: `pack.ps1` stays ASCII.
- `docs/RELEASE.md` §4 packs by hand today, and expects exactly one file: no `.snupkg`.
- No change to C# code, the project file, dependencies or the version. No tag, no push, no publish.

## Steps

1. Write the three scripts in `packaging/`, with only the library name changed; `pack.sh` is executable.
2. Point `docs/RELEASE.md` §4 at them, with the warning about untracked files.
3. `CLAUDE.md`: add the scripts to *Project layout*, with the same warning, and mention them next to the `dotnet pack`
   command of *Build & test*.
4. Test them in scratch clones, never in the working repository.

## Acceptance criteria

- In a clone with an old package, leftover build output and an untracked file, the scripts remove all three and leave
  exactly `Enigma.Core.3.0.1.nupkg` in `artifacts/`, from any current directory.
- That package bundles `README.md`, `LICENSE.md` and `enigma-core-128.png`, and declares the expected dependencies.
- A missing `<Version>`, a missing tool and a folder that is not a repository root each stop the script with a clear
  message and a non-zero exit code, before anything is deleted. A failed `dotnet pack` also exits non-zero.
- `pack.ps1` is ASCII and uses only syntax Windows PowerShell 5.1 accepts; `pack.bat` is CRLF in the working tree.
- The scripts differ from those of Enigma.DataEncryption by the library name alone.
- The solution builds with 0 warnings and the whole suite passes.

## Out of scope

- Pushing to nuget.org, tagging, signing and CI.
- A new release: the scripts are not part of the package.
- The other libraries that have no packaging script.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One script or three? | Three: `.sh`, `.ps1`, `.bat` | What Enigma.DataEncryption has, and Enigma.Icons and Enigma.Avalonia too | `pack.sh` alone: nothing for Windows |
| Change the behaviour of the model? | No | Three sibling repositories share it; a variant here would have to be maintained apart | Extra options (dry run, output folder) |
| Keep `git clean -dxf`? | Yes | The package is then built from tracked files alone | Deleting only `bin/`, `obj/` and `artifacts/`: an untracked source file would still be compiled in |
| Ask before cleaning, or run the tests? | Neither | The model does neither, and the runbook runs the tests just before | A prompt; a test step |
| The `dotnet pack` command in `CLAUDE.md`? | Kept, with a pointer to the scripts | It still works and deletes nothing, so it is the safe one for a trial pack | Replacing it |
| Release notes? | Unchanged | Nothing changes for a user of the package | An entry in `RELEASENOTES.md` |
| Automated tests for the scripts? | No, scratch clones | No script-test framework here, and the siblings have none | A new test dependency |
