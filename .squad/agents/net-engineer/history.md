# .NET Engineer — History

## Core Context

- **Role:** Backend Developer
- **Joined:** 2026-11-11
- **Project:** ServiceBusExplorer — Windows desktop tool for administering Azure messaging entities
- **Stack:** C#, .NET Framework, WinForms, Azure messaging SDKs

## Learnings

<!-- Append new learnings below -->

- 2026-11-30, #944 revision 37ab56a. The pilot now applies the persisted Entra.SystemBrowserOnly before connecting, and both targets bind the existing logout item to the same in-process credential cache reset. Real MainForm and menu tests passed in each of two disposable Windows roaming profile configurations (3/3 for true and false), including SDK token-credential and interactive browser/broker object replacement after logout. No live identity was used.

2026-11-30. Phase 4 release rehearsal, ff81d1cae60a93dfb93a4a171958b2a70015f439. An absolute SBE_ARTIFACTS_ROOT selected per SHA, target and architecture isolates both restore data and builds by project name (including sibling pilot projects). The retained Framework layout is bin/ServiceBusExplorer/Release under that root. Unset the variable for default IDE outputs. SDK 11.0.100 verified Release/path properties and GeneratePilotAppConfig with the corrected .NET Framework 4.7.2 SKU and original WCF exclusion.