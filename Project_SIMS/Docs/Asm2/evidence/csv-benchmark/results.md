### Student, 10000 rows
| Measure | Result |
|---|---|
| Student x10000: bulk write (AddRange 10000 rows, one call) | 128.6 ms |
| CSV file size | 2.5 MB |
| cold read (new instance, parse the whole file) | 163.6 ms |
| Managed heap held after loading (retained) | 4 MB |
| warm GetAllAsync (avg of 5) | 0.0 ms |
| GetByIdAsync, row in the middle (avg of 20) | 0.2 ms |
| GetByIdAsync, last row (avg of 20) | 0.3 ms |
| FindAsync StudentId contains "SE1234" (avg of 5) | 5.3 ms |
| GetPagedAsync page 1, size 20 (avg of 5) | 3.8 ms |
| GetPagedAsync middle page, size 20 (avg of 5) | 1.9 ms |
| single AddAsync on a file with N rows (avg of 5) | 63.3 ms |
| single Update (avg of 5) | 80.6 ms |
| single Remove (avg of 5) | 77.2 ms |
| Students page: page 1, no search (first call) | 177.3 ms |
| Students page: page 1, no search (avg of 5) | 4.4 ms |
| Students page: search "First123" (avg of 5) | 6.9 ms |
| Students page: sort by name, middle page (avg of 5) | 10.8 ms |
| Peak working set of the whole process | 94 MB |

### Student, 100000 rows
| Measure | Result |
|---|---|
| Student x100000: bulk write (AddRange 100000 rows, one call) | 1123.6 ms |
| CSV file size | 24.8 MB |
| cold read (new instance, parse the whole file) | 3163.4 ms |
| Managed heap held after loading (retained) | 41 MB |
| warm GetAllAsync (avg of 5) | 0.8 ms |
| GetByIdAsync, row in the middle (avg of 20) | 5.6 ms |
| GetByIdAsync, last row (avg of 20) | 10.9 ms |
| FindAsync StudentId contains "SE1234" (avg of 5) | 45.3 ms |
| GetPagedAsync page 1, size 20 (avg of 5) | 74.5 ms |
| GetPagedAsync middle page, size 20 (avg of 5) | 54.5 ms |
| single AddAsync on a file with N rows (avg of 5) | 1149.5 ms |
| single Update (avg of 5) | 1063.0 ms |
| single Remove (avg of 5) | 1544.3 ms |
| Students page: page 1, no search (first call) | 3663.6 ms |
| Students page: page 1, no search (avg of 5) | 129.5 ms |
| Students page: search "First123" (avg of 5) | 202.8 ms |
| Students page: sort by name, middle page (avg of 5) | 206.2 ms |
| Peak working set of the whole process | 392 MB |

### Student, 500000 rows
| Measure | Result |
|---|---|
| Student x500000: bulk write (AddRange 500000 rows, one call) | 11370.4 ms |
| CSV file size | 124.1 MB |
| cold read (new instance, parse the whole file) | 10257.4 ms |
| Managed heap held after loading (retained) | 206 MB |
| warm GetAllAsync (avg of 5) | 4.8 ms |
| GetByIdAsync, row in the middle (avg of 20) | 10.2 ms |
| GetByIdAsync, last row (avg of 20) | 17.1 ms |
| FindAsync StudentId contains "SE1234" (avg of 5) | 56.9 ms |
| GetPagedAsync page 1, size 20 (avg of 5) | 96.4 ms |
| GetPagedAsync middle page, size 20 (avg of 5) | 63.8 ms |
| single AddAsync on a file with N rows (avg of 5) | 4104.2 ms |
| single Update (avg of 5) | 4870.6 ms |
| single Remove (avg of 5) | 2800.3 ms |
| Students page: page 1, no search (first call) | 8069.3 ms |
| Students page: page 1, no search (avg of 5) | 310.0 ms |
| Students page: search "First123" (avg of 5) | 544.4 ms |
| Students page: sort by name, middle page (avg of 5) | 1947.7 ms |
| Peak working set of the whole process | 1473 MB |

### Enrollment, 100000 rows
| Measure | Result |
|---|---|
| Enrollment x100000: bulk write (AddRange 100000 rows, one call) | 446.2 ms |
| CSV file size | 20.7 MB |
| cold read (new instance, parse the whole file) | 701.3 ms |
| Managed heap held after loading (retained) | 16 MB |
| FindAsync CourseId == x (avg of 5) | 8.5 ms |
| GetPagedAsync page 1 with SemesterId filter (avg of 5) | 20.9 ms |
| single AddAsync on a file with N rows (avg of 3) | 221.8 ms |
| Peak working set of the whole process | 173 MB |

### Enrollment, 1000000 rows
| Measure | Result |
|---|---|
| Enrollment x1000000: bulk write (AddRange 1000000 rows, one call) | 3172.5 ms |
| CSV file size | 206.7 MB |
| cold read (new instance, parse the whole file) | 13385.0 ms |
| Managed heap held after loading (retained) | 161 MB |
| FindAsync CourseId == x (avg of 5) | 52.2 ms |
| GetPagedAsync page 1 with SemesterId filter (avg of 5) | 288.6 ms |
| single AddAsync on a file with N rows (avg of 3) | 4338.1 ms |
| Peak working set of the whole process | 1186 MB |

