# Student Tracker (ITELEC2 Week 6 capstone)

Windows Forms (.NET 8), SQL Server LocalDB, ClickOnce.

## Run it
1. Install Visual Studio with the **.NET desktop development** workload (and LocalDB).
2. Run `Database/setup.sql` (SSMS, Azure Data Studio, or `sqlcmd -S "(localdb)\MSSQLLocalDB" -i Database\setup.sql`).
3. Check the connection string in `appsettings.json`.
4. Open the project, restore packages, run. Click **Create account**, then sign in.

## Activity checklist -> where it is
| Requirement | Where |
|---|---|
| Multi-form: LoginForm via ShowDialog, user name passed by constructor, X ends program | `Program.cs`, `LoginForm.cs`, `MainForm.cs` |
| File handling in user's AppData, catches `UnauthorizedAccessException`/`IOException` | `SettingsStore.cs` |
| CSV report with header, date, quoted fields, doubled quotes | `CsvExporter.cs` |
| Salted PBKDF2 (16-byte salt, 600,000 iterations, SHA-256, 32-byte hash, FixedTimeEquals) | `PasswordHasher.cs`, `AuthService.cs` |
| One generic login message | `LoginForm.cs` |
| No secrets or test accounts in source; parameterized queries | `appsettings.json` (Windows auth, no password), `AuthService.cs`, `MainForm.cs` |
| Version shown; log with time, level, version, message; no passwords logged | `Logger.cs`, title bar, About box |
| Part A patch plan | `Docs/PartA_PatchPlan.md`, `PartA_Helpdesk_Patch/Store.cs` |
| Part C ClickOnce guide and results table | `Docs/PartC_ClickOnce_Test_Log.md` |
| Part D plan | `Docs/PartD_MaintenanceAndPatchingPlan.md` |

## Before submitting
Commit with a clear message (`git add . && git commit -m "Add login, report, logging for Week 6"`), publish, do the clean-machine and update tests, then fill in the dates and results in the Docs files.

Note: this code was written by reading and was not compiled where it was prepared. Build it once in Visual Studio and fix any small errors before publishing.
