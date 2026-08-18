# ADR 0001: Begin as a modular monolith

- **Status:** Accepted
- **Date:** 2026-08-18

## Context

Smartboxx has six anticipated capability areas, but their operational characteristics and seams are not yet proven. Starting with one service per capability would add deployment, observability, networking, and consistency costs before those costs buy useful independence.

## Decision

Build one ASP.NET Core API deployable containing six explicitly bounded capability modules: documents, contact centre, software delivery, testing, API intelligence, and value. Keep shared platform code vendor-neutral. Treat the API host as a thin composition root and enforce dependencies from the host to modules to platform.

The Angular application remains a separate browser artifact. Provider adapters and background workers are repository extension points rather than new deployables by default.

## Consequences

- Local development and atomic changes remain simple.
- In-process calls are possible, but module internals and data ownership must remain isolated.
- Cross-module contracts must be deliberate and testable.
- A module can later be extracted when scaling, reliability, security, or team autonomy provides evidence for doing so.
- Independent deployment is not implied by a module directory.
