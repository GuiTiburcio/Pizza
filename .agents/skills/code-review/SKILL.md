---
name: code-review
description: "Review the changes since a fixed point (commit, branch, tag, or merge-base) along two axes: Standards (does the code follow this repo's documented coding standards?) and Spec (does the code match what the originating issue/spec asked for?). Runs two separate review passes and reports them side by side. Use when the user wants to review a branch, a PR, work-in-progress changes, or asks to \"review since X\"."
---

## Pizza precedence (read first)

Matt Pocock — MIT; see [LICENSE](LICENSE) and [ORIGIN.md](ORIGIN.md). **Security Shield V2.0 prevails in every conflict.** Read the repository-root `AGENTS.md`, `CLAUDE.md`, `.agents/rules/seguranca-pizza.md`, `.agents/rules/build-offline.md` and applicable PO authorization/gates before acting, even if rules are not loaded automatically. Use only local inputs and tools: no network, downloads or external services. P0 BLOCKED remains binding; a skill is not authorization. If rules, evidence or permission are missing, stop the affected action and report NV. No autonomous delegation. Use Portuguese in chat.

Two-axis review of the changes since a fixed point the user supplies:

- **Standards**: does the code conform to this repo's documented coding standards?
- **Spec**: does the code faithfully implement the originating issue / spec?

Run two separate passes against the same pinned evidence, keeping notes and findings separate. This is not equivalent to independent fresh-context reviewers: record that limitation. If independent reviewers are required, the PO assigns them separately; this skill never launches agents. Use a locally supplied issue/spec snapshot; no tracker setup or live lookup.

## Process

### 1. Pin the fixed point

Whatever the user said is the fixed point (a commit SHA, branch name, tag, `main`, `HEAD~5`, etc.). If they didn't specify one, ask for it.

In an authorized local repository, use read-only inspection: `git diff --no-ext-diff --no-textconv --merge-base <fixed-point>` plus the inventory of untracked files (`git ls-files --others --exclude-standard`). Inspect untracked contents only when explicitly in scope. List commits with `git log <fixed-point>..HEAD --oneline`. Pin resolved base and HEAD, distinguish committed from working-tree changes, and report drift. For a PR, use the supplied immutable diff and base/head IDs. No `git fetch`, pull, checkout, reset, rebase, maintenance, external diff or text conversion; no network or writes during review. Do not execute untrusted repository content.

Before going further, confirm the fixed point resolves (`git rev-parse <fixed-point>`) and the diff is non-empty. A bad ref or empty diff should fail here, not inside two parallel sub-agents.

### 2. Identify the spec source

Look for the originating spec, in this order:

1. Issue references in the commit messages (`#123`, `Closes #45`, GitLab `!67`, etc.), resolved from an authorized local snapshot or supplied material.
2. A path the user passed as an argument.
3. A spec file under `docs/`, `specs/`, or `.scratch/` matching the branch name or feature.
4. If nothing is found, ask the user where the spec is. If they say there isn't one, the **Spec** pass reports "no spec available" (NV, not PASS).

### 3. Identify the standards sources

Search the repo for every file that documents how code should be written. When `CODING_STANDARDS.md` or `CONTRIBUTING.md` exists, it must be on the list.

On top of whatever the repo documents, the Standards axis always carries the **smell baseline** below: a fixed set of Fowler code smells (_Refactoring_, ch.3) that applies even when a repo documents nothing. Two rules bind it:

- **The repo overrides.** A documented repo standard always wins; where it endorses something the baseline would flag, suppress the smell.
- **Always a judgement call.** Each smell is a labelled heuristic ("possible Feature Envy"), never a hard violation. Like any standard here, skip anything tooling already enforces.

Each smell reads *what it is* → *how to fix*; match it against the diff:

- **Mysterious Name**: a function, variable, or type whose name doesn't reveal what it does or holds. → rename it; if no honest name comes, the design's murky.
- **Duplicated Code**: the same logic shape appears in more than one hunk or file in the change. → extract the shared shape, call it from both.
- **Feature Envy**: a method that reaches into another object's data more than its own. → move the method onto the data it envies.
- **Data Clumps**: the same few fields or params keep travelling together (a type wanting to be born). → bundle them into one type, pass that.
- **Primitive Obsession**: a primitive or string standing in for a domain concept that deserves its own type. → give the concept its own small type.
- **Repeated Switches**: the same `switch`/`if`-cascade on the same type recurs across the change. → replace with polymorphism, or one map both sites share.
- **Shotgun Surgery**: one logical change forces scattered edits across many files in the diff. → gather what changes together into one module.
- **Divergent Change**: one file or module is edited for several unrelated reasons. → split so each module changes for one reason.
- **Speculative Generality**: abstraction, parameters, or hooks added for needs the spec doesn't have. → delete it; inline back until a real need shows.
- **Message Chains**: long `a.b().c().d()` navigation the caller shouldn't depend on. → hide the walk behind one method on the first object.
- **Middle Man**: a class or function that mostly just delegates onward. → cut it, call the real target direct.
- **Refused Bequest**: a subclass or implementer that ignores or overrides most of what it inherits. → drop the inheritance, use composition.

### 4. Run the two review passes separately

Complete Standards, then Spec against the same pinned diff, with separate notes. Preserve both briefs below; do not launch sub-agents. Report missing evidence as NV. For the P0 verifier, the author and restorer cannot substitute for the PO-designated independent reviewer.

**Standards pass** should include:

- Both diff commands and the commit list.
- The list of standards-source files you found in step 3, **plus the smell baseline from step 3**.
- The brief: "Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls: documented-standard breaches can be hard, but baseline smells are always judgement calls, and a documented repo standard overrides the baseline. Skip anything tooling enforces. Under 400 words."

**Spec pass** should include:

- Both diff commands and the commit list.
- The path or supplied local contents of the spec.
- The brief: "Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong. Quote the spec line for each finding. Under 400 words."

If the spec is missing, mark Spec NV and note this in the final report. Cite applicable SEC-/PRIV-/TST-* rules, evidence, severity and minimal correction per finding. Do not publish comments, fix files or approve a merge under a read-only review.

### 5. Aggregate

Present the two reports under `## Standards` and `## Spec` headings, verbatim or lightly cleaned. Do **not** merge or rerank findings, because the two axes are deliberately separate (see _Why two axes_).

End with a one-line summary: total findings per axis, and the worst issue _within each axis_ (if any). Don't pick a single winner across axes: that's the reranking the separation exists to prevent.

## Why two axes

A change can pass one axis and fail the other:

- Code that follows every standard but implements the wrong thing → **Standards pass, Spec fail.**
- Code that does exactly what the issue asked but breaks the project's conventions → **Spec pass, Standards fail.**

Reporting them separately stops one axis from masking the other.
