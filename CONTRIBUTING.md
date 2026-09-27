# Contributing

Frontier Rail Idle is developed in small slices.

## Source of truth

GitHub is authoritative for code, PRD, architecture, roadmap and current implementation state.

Do not rely on stale chat context when repository state can be checked.

## Branch / PR workflow

- work on a dedicated branch per slice
- keep PRs narrowly scoped
- prefer squash merge
- do not merge work that hides required behavior behind placeholders/TODOs
- do not mix unrelated refactors into gameplay slices

## Review severity

### BLOCKER
Must be fixed before merge.

Examples:

- data loss/corrupt saves
- core economy correctness bug
- security/privacy issue
- broken build
- architecture violation that makes the core hard to change safely

### MAJOR
Must be fixed before merge.

Examples:

- incorrect product behavior
- missing important tests for risky domain logic
- serious performance problem
- major maintainability regression

### HARDENING
Valuable improvement that may be deferred when explicitly documented.

## Merge gate

Before merge:

1. exact PR head is known
2. branch is not behind base
3. required checks/tests pass
4. PR is mergeable
5. BLOCKER = 0
6. MAJOR = 0
7. scope matches the slice
8. product behavior matches the locked PRD

A green check alone is never permission to merge.

## Cost discipline

Development cash spend stays as close to 0 DKK as practical until the core gameplay has been proven.

Any paid asset/tool should have a concrete reason: significant time saved or material launch-quality improvement.
