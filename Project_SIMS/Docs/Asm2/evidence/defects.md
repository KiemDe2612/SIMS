# Defects found by the tests

Pre-filled only from git commits whose message has a `fix:` line that names the test that found the defect ("found by <TestClass>").
Add a row by hand for defects found without a commit message.

| ID | Found by | Root cause and fix | Fix commit | Retest result |
|---|---|---|---|---|
| DEF-001 | FacultyOwnershipSecurityTests | faculty could open and save grades of courses they do not teach | 95d5d6e | Pass (4/4 tests in FacultyOwnershipSecurityTests) |
| DEF-002 | CsvRepositoryInterruptedWriteTests | `CsvRepository.AddRangeAsync` updated the in-memory list before the file was saved, so rows from a failed save were written by the next save. Fixed: the list is replaced only after Save succeeds. Status: Closed | not committed | Pass (3/3 tests, including UT-308, run 11/12/2026 10:26) |
| DEF-003 | Manual UI check, then StudentCreateIntegrationTests | Administrator could not add a student: (1) `CreateStudentDto.Email` was required but the form has no Email field; (2) the default password `<StudentId>@123` had no lowercase letter, which Identity rejects. Fixed: Email is optional (the account is `<studentid>@sims.com`) and the password suffix is `@Sims123`. Status: Closed | not committed | Pass (the new test failed before the fix; passes in the 410 run, 11/12/2026 13:11) |
