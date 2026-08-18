# Architecture overview

## Shape

Smartboxx starts as a modular monolith. `apps/api` is the only backend deployable and acts as the composition root. `apps/web` is the browser deployable. Each directory under `modules` represents a business capability boundary, not a separate service or host.

The initial capability modules are:

1. documents;
2. contact centre;
3. software delivery;
4. testing;
5. API intelligence; and
6. value.

## Dependency rules

Dependencies point inward:

```text
apps/api -> modules -> platform
apps/web -> HTTP API contracts (when introduced)
```

`platform` contains only stable, vendor-neutral primitives and contracts. It must not depend on a capability module or vendor SDK. A module may use platform contracts but must not reach into another module's internals. Cross-module collaboration will occur through explicit public contracts or events defined by the owning boundary.

Providers adapt external vendor services behind application-owned contracts. Workers host asynchronous execution when it becomes necessary, while the API remains the composition root for request/response behavior. Neither providers nor workers may become a shortcut around module boundaries.

## Data and delivery boundaries

Modules will own their domain model and persistence schema. Direct access to another module's tables is prohibited. The monolith may share a physical database initially, but schema ownership must remain explicit so a boundary can be extracted later without first untangling its model.

Only operational need—not the directory structure—justifies a future independently deployable service. Until then, all six capabilities are built into and deployed with the single API host.

## Testing

Unit tests belong alongside their owning module when introduced. `tests` contains composition, architecture, and end-to-end checks. The baseline smoke tests verify that the API starts, all six modules compose, and the Angular root shell exists.
