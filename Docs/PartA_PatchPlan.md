# Part A: Safe patch plan (Helpdesk app) - about 2 minutes spoken

## 1. What each file does (notes I wrote while reading)
- **Program.cs**: asks for user and password, then loops on a menu (new ticket, list, exit).
- **Auth.cs**: reads `users.txt` (`user:pass`) and compares plain text.
- **Store.cs**: appends `who,title,OPEN` to `tickets.csv` and prints every line.

## 2. Reproduce
Sign in as `ana`, add the ticket `Printer, 2nd floor`, list tickets.
- File line: `ana,Printer, 2nd floor,OPEN`
- Screen shows: `Printer [ 2nd floor] by ana`  (status should be `OPEN`)

## 3. Cause
`Store.Add` writes the title without quoting, so the comma makes a 4th column.
`Store.ListAll` (`line.Split(',')` then `f[2]`) assumes exactly 3 fields, so `f[2]` is the second half of the title, not the status.

## 4. Smallest change
Only `Store.ListAll`: user = first field, status = last field, title = everything between.
```csharp
var title = string.Join(",", f, 1, f.Length - 2);
Console.WriteLine(title + " [" + f[f.Length - 1] + "] by " + f[0]);
```
It also repairs rows already saved with commas. The file format, `Add`, and login are untouched. See `PartA_Helpdesk_Patch/Store.cs`.

## 5. Tests
| Case | Input | Expected |
|---|---|---|
| Failing case | `Printer, 2nd floor` | `Printer, 2nd floor [OPEN] by ana` |
| Already worked | `Broken mouse` | `Broken mouse [OPEN] by ana` |
| Already worked | an old row from before the patch | same output as before |
| Edge | empty title (`ana,,OPEN`) | ` [OPEN] by ana` |
| Edge | title with a quote mark | prints the quote as typed |

## 6. Version and back up
Copy `tickets.csv` to `tickets.backup-DATE.csv`. Commit and tag the current code `v1.0.0`. Fix on a branch `fix/comma-title`, commit "Fix ticket list when title contains comma", merge, tag `v1.0.1`.

## 7. Publish and go back
Publish `v1.0.1`; keep the `v1.0.0` build. To go back: redeploy `v1.0.0` and restore the CSV backup if data changed (this patch does not change the data format, so rollback is safe).

## 8. Watch after release
The app has no log, so: ask the reporting user to confirm the fix, check that the list still shows old tickets correctly, and note any crash reports for a week.

## 9. Risks I report instead of silently fixing
| File | Risk | Why it matters |
|---|---|---|
| Program.cs | Hard-coded `admin` / `admin123` backdoor | Anyone reading the source can sign in. **Needs its own reviewed patch.** |
| Program.cs | `"Wrong password for " + u` | Confirms that the user exists |
| Auth.cs | Plain-text passwords in `users.txt` | A leaked file exposes every password |
| Auth.cs, Store.cs | Hard-coded `C:\Users\Dev\Desktop\...` paths | Breaks on any other computer |
| Auth.cs | No try/catch; `parts[1]` crashes on a malformed line or missing file | App crashes |
| Store.cs | `who` may be null; title not validated or length-limited; a title with a newline still breaks the file | Bad data in the file |
| Store.cs | `ListAll` crashes on a line with fewer than 3 fields | App crashes |
| All | No logging, no version number | Nobody can tell what happened or which build failed |
