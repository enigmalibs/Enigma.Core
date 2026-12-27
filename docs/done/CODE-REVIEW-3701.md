# CODE-REVIEW-3701 — [Medium] Validate otpauth URIs on parse — DONE

**Branch:** `review/code-review-3701-otpauth-validation`
**Plan:** `docs/plan/CODE-REVIEW-3701.md` · finding EXC-04

## Summary

`ParseUri` and `BuildUri` share one set of rules, so a scanned or pasted URI is refused at once instead of failing
later. A colon in the issuer or the account name is refused in both directions, as the Key URI format requires; the
label therefore always splits the way it was built.

## Files touched

- Modified: `src/Enigma.Core/Otp/{OtpProvisioningService,IOtpProvisioningService}.cs`,
  `tests/Enigma.Core.UnitTests/Otp/OtpProvisioningTests.cs`, `docs/guides/otp.md`, `RELEASENOTES.md`

## Decisions taken at build time

- The shared rule returns a description of the problem and each caller picks its exception type, rather than having
  `ParseUri` catch and translate argument exceptions.

## Deviations & follow-ups

- Stricter on input from the wild: a URI whose label contains an extra colon used to parse, into a wrong issuer and
  account, and is now refused. Recorded under *Breaking changes*.

## Build/test evidence

- Baseline: see `docs/done/CODE-REVIEW-A087.md`.
- Build 0 warnings; 2002 passed, 0 failed (17 new cases); existing round-trip and exact-string tests unchanged.
