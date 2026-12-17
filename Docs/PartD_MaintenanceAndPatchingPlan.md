# Student Tracker - Maintenance and Patching Plan

## Release history
| Version | Date | What changed |
|---|---|---|
| 1.0.0 | (date of your first publish) | First ClickOnce release: login form with salted PBKDF2, main form, setting saved to AppData, CSV report, log file, version display |
| 1.0.1 | (date of your update test) | Update test: visible label change (fill in what you changed) |

## How users get updates
Installed with ClickOnce from `(your publish folder / share / website)`. Update setting: `(what you chose, e.g. check before the app starts)`. Each release raises the Publish version (1.0.0.0 -> 1.0.1.0). Deployment type: `(framework-dependent or self-contained, as you chose)`.

## Reporting a problem
Send a message to `(your contact)` with: the version (shown in the title bar and About), the steps taken, what you expected, and what happened. Attach `%AppData%\StudentTracker\app.log` if possible.

## Priority (my own rule)
- **Urgent**: data loss, a security flaw (for example a leaked or guessable login), or the app will not start. Reply the same day; ship a fix within 2 days.
- **Normal**: wrong output, a confusing message, or a cosmetic issue. Fix in the next planned release within 2 weeks.

## Patch procedure
1. Reproduce the problem and write down exactly what is seen.
2. Find the cause (which line and why).
3. Make the smallest change on a Git branch; no unrelated changes.
4. Test the failing case plus at least two cases that already worked.
5. Back up the database (and settings file if it is touched), commit, tag the version.
6. Publish with ClickOnce (Release build, raised version).
7. Watch the log for errors for one week. Other problems found are reported separately, not mixed into the fix.

## Rollback
Republish the previous tagged build (checkout the tag, rebuild Release, publish with a higher version number so users are updated back), restore the database backup if data was changed, and tell users what happened.

## Monitoring
`%AppData%\StudentTracker\app.log`, one line per event: `time|level|version|message`. Records app start, logins (success and failed, by user name), account creation, and failed saves/exports/loads. I read it after every release and when a problem is reported. **Never logged:** passwords, hashes, salts, connection strings.

## Known risks
| Risk | Owner |
|---|---|
| Installs are unsigned/self-signed, so Windows warns about the publisher; a real certificate is needed for public release | Me |
| Each computer needs its own database created with `Database/setup.sql` and a matching connection string in `appsettings.json` | Me |
| No account lockout after repeated failed logins (failed logins are only logged) | Me |
| No password reset feature | Me |
| (Add every problem from your clean-machine test here) | Me |
