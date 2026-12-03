# Security

## The short version

This mod is a read-only UI patch. It draws a status marker and a tooltip on
existing trade / load-out rows. It does not talk to the network, does not write
save files, and does not load any other mod's DLL.

## What it can touch

| area | reads | writes |
| --- | --- | --- |
| UI row | the books and quest info already on the open trade / load-out screen | nothing |

The only reflection it does is on `BookOutcomeDoer_GiveQuest.quest` to read the
quest state; if that field cannot be resolved, it logs one warning and disables
the marker instead of throwing.

## Reports worth filing privately

- A patch that executes or loads untrusted code outside the intended Harmony hook.
- A path that writes outside the mod's own directory.

File these through **GitHub Security Advisories** on this repository
(Security → Report a vulnerability) rather than a public issue. If the advisory
form is unavailable, open a normal issue with no details and ask for a private
channel.

## Not a vulnerability

- Your mod list, save names or paths appearing in a local log. Redact them
  before pasting into a public issue.
- A marker not appearing because the book does not grant a quest, or the quest
  location has not been revealed yet.
- The static CI check missing a runtime-only issue — that is a normal bug report.

## Scope

Only the code in this repository. RimWorld itself, Harmony, and any other mod are
out of scope, and so is anything that depends on running against a modified or
pirated game install.
