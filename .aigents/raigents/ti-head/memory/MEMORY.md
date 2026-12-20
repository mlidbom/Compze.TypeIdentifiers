# ti-head's memory
- [Release order and notice from upstream](release-order-and-notice-from-upstream.md) — DI/Threading/Utilities and Internals.Sql, then TI, then Compze; who warns me; infra-head (Compze.Infrastructure) is downstream too
- [What Compze needs around a release](what-compze-needs-around-a-release.md) — notice before, breaking waits for its move, no InternalsVisibleTo, SqlClient hack
- [What the consumer heads need in a release notice](what-the-consumer-heads-need-in-a-release-notice.md) — each break with its way past, run-time changes apart, what is written above all
- [Keep main still while a release starts](keep-main-still-while-a-release-starts.md) — no push to main between the go and publish.yml's approved-commit check
- [Build tooling stays a copy per fproj](build-tooling-stays-a-copy-per-fproj.md) — Magnus declined sharing it: coupling costs more than drift
- [A go is an imperative and covers only what was asked](a-go-is-an-imperative-and-covers-only-what-was-asked.md) — no pow or restructuring without Magnus seeing its calls; "OK" is no go
- [A breaking release goes through a trial pack](a-breaking-release-goes-through-a-trial-pack.md) — trial outside the checkout, heads' ready, then go; Codex haigents leave gh/C-Release to me
