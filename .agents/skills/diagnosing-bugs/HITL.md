# Human-in-the-loop reproduction (offline)

Adapted from Matt Pocock's `scripts/hitl-loop.template.sh` (see LICENSE and ORIGIN.md). Apply the precedence in [SKILL.md](SKILL.md).

1. Agree on the synthetic scenario, authorized environment and exact expected observation with the PO.
2. Give one numbered action at a time; wait for explicit completion. Capture only an allowlisted result (yes/no, error category, timing band), never a sign-in, raw error dump, path, screenshot or secret.
3. Record the action ID, expected result, observed result and red/green/NV in chat or an authorized protected location. Repeat the same sequence after a change.
4. If an observation cannot be captured safely or the human is unavailable, stop and report NV. No script, network, file write or installation is required.
