# Defects found by the tests

Pre-filled only from git commits whose message has a `fix:` line that names the test that found the defect ("found by <TestClass>").
Add a row by hand for defects found without a commit message.

| ID | Found by | Root cause and fix | Fix commit | Retest result |
|---|---|---|---|---|
| DEF-001 | FacultyOwnershipSecurityTests | faculty could open and save grades of courses they do not teach | 95d5d6e | Pass (4/4 tests in FacultyOwnershipSecurityTests) |
| DEF-002 | CsvRepositoryInterruptedWriteTests | `CsvRepository.AddRangeAsync` updated the in-memory list before the file was saved, so rows from a failed save were written by the next save. Fixed: the list is replaced only after Save succeeds. Status: Closed | not committed | Pass (3/3 tests, including UT-308, run 11/12/2026 10:26) |
| DEF-003 | Manual UI check, then StudentCreateIntegrationTests | Administrator could not add a student: (1) `CreateStudentDto.Email` was required but the form has no Email field; (2) the default password `<StudentId>@123` had no lowercase letter, which Identity rejects. Fixed: Email is optional (the account is `<studentid>@sims.com`) and the password suffix is `@Sims123`. Status: Closed | not committed | Pass (the new test failed before the fix; passes in the 410 run, 11/12/2026 13:11) |
| DEF-004 | Code review, then CsvRepositoryInterruptedWriteTests | CSV `Update` and `RemoveRange` changed the cached list before saving, so a failed save left the change in memory. Fixed: the list is replaced only after the save. An object that the caller edited in place keeps its new values. Status: Closed | not committed | Pass (the delete test failed before its fix; 417 run, 11/12/2026 14:13) |
| DEF-005 | Manual UI check | The dashboard chart showed fixed sample data with departments that do not exist. Fixed: it counts the stored students. Status: Closed | not committed | Pass (DashboardIntegrationTests, same run) |
| DEF-006 | Code review, then StudentEditDeleteIntegrationTests | Student Edit and Delete found the account by `<studentid>@sims.com`, so another e-mail meant the name was not updated and a deleted student stayed active. Fixed: the account is found by the student's UserId. Status: Closed | not committed | Pass (same run) |
| DEF-007 | StudentEditDeleteIntegrationTests | Delete could return error 500 after the Edit page had been opened and the account had changed: the student cache kept the related account object and wrote the old copy back. Fixed: related objects are dropped from a cached student. Status: Closed | not committed | Pass (the test failed before the fix; same run) |
