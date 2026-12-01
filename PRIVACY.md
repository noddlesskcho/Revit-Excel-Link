# ScheduleDock privacy policy

Last updated: 1 December 2026

This policy covers ScheduleDock, an add-in for Autodesk Revit published by Pnyx SG. ScheduleDock was formerly
published on GitHub as Revit-Excel Link.

## What ScheduleDock does with your data

ScheduleDock works entirely on your computer.

- It reads and writes only the Revit model you have open and the Excel files you choose to export or import.
- It does not collect, store or send model data, file contents, personal data or usage statistics to Pnyx SG
  or to anyone else.
- It needs no account, licence or sign-in.

## Data stored on your computer

- **Log files**, kept for 30 days, in `%LOCALAPPDATA%\RevitScheduleSync\Logs`. They record what the add-in did
  and any errors, and can include file paths and element ids from your model. They never leave your computer
  unless you send them to us yourself.
- **Import reports and history**, in `%LOCALAPPDATA%\RevitScheduleSync\Reports`. They list the changes applied
  to your model during an import.
- **Update notice**, a small file in `%LOCALAPPDATA%\RevitScheduleSync` that remembers which new version you
  were already told about.
- **Export profiles**, only where you choose to save them.

You can delete these folders at any time. Uninstalling ScheduleDock does not remove them.

## Network access

ScheduleDock makes one kind of network request: it asks GitHub
(`github.com/noddlesskcho/Revit-Excel-Link/releases/latest`) whether a newer version exists. The request sends
no model, personal or usage data. Like any web request, it reveals your IP address to GitHub, which handles it
under the [GitHub privacy statement](https://docs.github.com/site-policy/privacy-policies/github-general-privacy-statement).
If the computer is offline, the check is skipped.

## Support requests

If you email support (pynxsg@gmail.com), we receive what you send, such as your email address, the diagnostics
text and any log files you attach. We use it only to answer your request and delete it when it is no longer
needed. The About window's "Email support" button only opens a draft in your own email program; nothing is
sent until you send it.

## Children

ScheduleDock is a professional design tool and is not directed at children.

## Changes to this policy

Changes are published in this file, and the date above is updated.

## Contact

Pnyx SG, pynxsg@gmail.com
