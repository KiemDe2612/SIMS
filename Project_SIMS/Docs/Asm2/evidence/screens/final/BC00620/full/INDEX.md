# BC00620 - full set (as screens 01-25)

Captured from the running app with Playwright (Microsoft Edge), 1366 px wide, database `SIMSDb_BC00620`, theme colour `#15803d`. The import shots use a copy of students-100.csv with IDs renamed to EN... so the first import is real.

| File | URL | Port | Captured at |
|---|---|---|---|
| `01-login-page.png` | `http://localhost:5162/Identity/Account/Login` | 5162 | 2026-12-11 03:17:43 |
| `02-admin-dashboard.png` | `http://localhost:5162/` | 5162 | 2026-12-11 03:17:49 |
| `03-students-page-1.png` | `http://localhost:5162/Students` | 5162 | 2026-12-11 03:17:53 |
| `04-students-middle-page.png` | `http://localhost:5162/Students?page=250` | 5162 | 2026-12-11 03:18:16 |
| `05-students-page-2.png` | `http://localhost:5162/Students?page=2` | 5162 | 2026-12-11 03:18:19 |
| `06-students-search.png` | `http://localhost:5162/Students?q=LD0000&departmentId=&sort=id` | 5162 | 2026-12-11 03:18:55 |
| `07-students-sorted.png` | `http://localhost:5162/Students?sort=dob_desc` | 5162 | 2026-12-11 03:19:15 |
| `08-import-before.png` | `http://localhost:5162/Students/Import` | 5162 | 2026-12-11 03:19:18 |
| `09-import-after-first.png` | `http://localhost:5162/Students/Import` | 5162 | 2026-12-11 03:19:22 |
| `10-import-after-second.png` | `http://localhost:5162/Students/Import` | 5162 | 2026-12-11 03:19:27 |
| `10b-import-after-second-top.png` | `http://localhost:5162/Students/Import` | 5162 | 2026-12-11 03:19:30 |
| `11-import-broken-rows.png` | `http://localhost:5162/Students/Import` | 5162 | 2026-12-11 03:19:35 |
| `12-reports-index.png` | `http://localhost:5162/Reports` | 5162 | 2026-12-11 03:19:44 |
| `12b-reports-index-top.png` | `http://localhost:5162/Reports` | 5162 | 2026-12-11 03:19:47 |
| `13-reports-semester-spring-2026.png` | `http://localhost:5162/Reports/Semester?semesterId=e77d25b6-63f2-4325-a01d-84bac5bd05dd` | 5162 | 2026-12-11 03:20:21 |
| `14-reports-semester-scale-2.png` | `http://localhost:5162/Reports/Semester?semesterId=e77d25b6-63f2-4325-a01d-84bac5bd05dd&scale=LetterGradeStrategy` | 5162 | 2026-12-11 03:20:34 |
| `15-reports-course-statistics.png` | `http://localhost:5162/Reports/Course/02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 5162 | 2026-12-11 03:20:37 |
| `16-faculty-courses.png` | `http://localhost:5162/Faculty` | 5162 | 2026-12-11 03:20:43 |
| `17-faculty-other-course-denied.png` | `http://localhost:5162/Identity/Account/AccessDenied?ReturnUrl=%2FFaculty%2FCourseGrades%2F02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 5162 | 2026-12-11 03:20:46 |
| `18-faculty-other-course-import-denied.png` | `http://localhost:5162/Identity/Account/AccessDenied?ReturnUrl=%2FFaculty%2FImportGrades%2F02e4e247-52f3-4270-bdb2-51eed5dbd1e3` | 5162 | 2026-12-11 03:20:49 |
| `19-faculty-own-course-grades.png` | `http://localhost:5162/Faculty/CourseGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5162 | 2026-12-11 03:21:21 |
| `19b-faculty-own-course-grades-top.png` | `http://localhost:5162/Faculty/CourseGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5162 | 2026-12-11 03:21:04 |
| `20-faculty-import-grades-before.png` | `http://localhost:5162/Faculty/ImportGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5162 | 2026-12-11 03:20:54 |
| `21-faculty-import-grades-with-error.png` | `http://localhost:5162/Faculty/ImportGrades/0b126278-0365-474e-b7ae-72bbfc988c43` | 5162 | 2026-12-11 03:20:59 |
| `22-faculty-students-denied.png` | `http://localhost:5162/Identity/Account/AccessDenied?ReturnUrl=%2FStudents` | 5162 | 2026-12-11 03:20:51 |
| `23-student-dashboard.png` | `http://localhost:5162/` | 5162 | 2026-12-11 03:21:26 |
| `24-student-students-denied.png` | `http://localhost:5162/Identity/Account/AccessDenied?ReturnUrl=%2FStudents` | 5162 | 2026-12-11 03:21:29 |
| `25-student-reports-denied.png` | `http://localhost:5162/Identity/Account/AccessDenied?ReturnUrl=%2FReports%2FSemester` | 5162 | 2026-12-11 03:21:32 |
