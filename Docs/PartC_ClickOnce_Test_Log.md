# Part C: ClickOnce publish and install test (fill in your own results)

## Publish steps (Visual Studio 2022; labels may differ slightly)
1. Right-click the project > **Publish**.
2. **New** > **Folder** > target **ClickOnce**.
3. Choose the publish folder, then where users install from (folder, share, or web site).
4. Settings: offline availability = Yes (Start menu shortcut); Publish version 1.0.0; decide on auto-increment.
5. Sign manifests: follow your instructor (self-signed = practice only).
6. Configuration: **Release**. Note framework-dependent vs self-contained.
7. **Finish**, then **Publish**. Open the publish folder: `setup.exe` / `.application` and the `Application Files` folder.

## Before the clean-machine test
On the second computer/user account: LocalDB installed, run `Database/setup.sql`, and make sure `appsettings.json` points to that server.

## Results
| Item | Result |
|---|---|
| Publish folder | |
| Release configuration | Yes / No |
| Deployment type | framework-dependent / self-contained |
| Signing choice | |
| Second computer or account used | |
| Install ran | Yes / No |
| Create account + log in | |
| Second form opened after login; X on login ends the program | |
| Setting saved and still there after close/reopen (`%AppData%\StudentTracker\settings.txt`) | |
| CSV opened in Excel; a name with a comma stays in one column | |
| Wrong password shows "Invalid username or password" | |
| Error caused on purpose (e.g. stop SQL, click Add) and log line appears | |
| Update test: changed what? | |
| Update test: was it offered/applied? Setting used | |
| Problems met (copy into the Known risks table) | |
