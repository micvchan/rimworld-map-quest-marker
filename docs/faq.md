# FAQ

## Why does some book have no marker?

Only books whose read outcome grants a quest (`BookOutcomeDoer_GiveQuest`) are
marked. Novels, textbooks, blueprints and other books are intentionally untouched.
A quest book whose location has not been revealed yet is also left unmarked.

## Which RimWorld versions are supported?

1.6 and 1.7. The same source compiles to a DLL for each version.

## Do I need Harmony?

Yes. `brrainz.harmony` is listed as a dependency in `About.xml`.

## Does this mod change my save or gameplay?

No. The patch only draws a label and a tooltip on existing UI rows. It does not
write save data, alter quest logic, change prices or affect trading. Disabling the
mod restores the vanilla display.

## A stack has several copies of the same quest — does the tooltip repeat them?

No. Copies of the same `Quest` instance are deduplicated in the tooltip; the row
keeps the highest-priority status among the stack.

## Does the marker change prices, relations or anything else?

No. It is display-only.
