# CODE-REVIEW-34D2 — [Low] Inject the clock, share the RNG

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-34d2-clock-and-rng`
**Run:** review/2026-12-27-review-fixes

**Finding:** SOLID-05 · **Severity:** Low · locations and rationale in `docs/review/2026-12-26-solution.md` § SOLID-05

## Objective

TOTP's convenience overloads read an injectable clock, and every random byte comes from one internal source.

## Context & constraints

- Two TOTP tests compare against a second read of the system clock and fail when a 30-second boundary falls between the two.
- Nine classes create their own `SecureRandom` beside the one in `RandomUtils`.

## Steps

1. Add a `TotpServiceFactory(IHotpServiceFactory, Func<DateTimeOffset>)` constructor; the existing one uses the system clock.
2. Add one internal provider holding the instance `RandomUtils` uses, and route every `new SecureRandom()` through it.
3. Rewrite the two clock-dependent tests on a fixed clock; mention the constructor in the OTP guide.

## Acceptance criteria

- The two tests no longer read the system clock.
- `new SecureRandom()` appears once under `src/`.
- A parallel test shows the shared source is safe when a cipher resumes on another thread.
- The build has no warning and the whole suite passes.

## Out of scope

- A public seam to replace the random source: a deterministic generator must not be reachable from production code.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Clock type? | `Func<DateTimeOffset>` | `TimeProvider` needs an extra package on `netstandard2.0` | `TimeProvider`, a custom `IClock` |
| Optional parameter or second constructor? | Second constructor | Keeps the existing constructor binary-compatible | Optional parameter |
