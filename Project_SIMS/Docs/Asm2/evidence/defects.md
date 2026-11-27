# Defects found by the tests

Pre-filled only from git commits whose message has a `fix:` line that names the test that found the defect ("found by <TestClass>").
Add a row by hand for defects found without a commit message.

| ID | Found by | Root cause and fix | Fix commit | Retest result |
|---|---|---|---|---|
| DEF-001 | FacultyOwnershipSecurityTests | faculty could open and save grades of courses they do not teach | 95d5d6e | Pass (4/4 tests in FacultyOwnershipSecurityTests) |
