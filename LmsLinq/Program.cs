//using LmsLinq;
//using LmsLinq.Data;
//using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS
//var db = LmsDb.CreateSeeded(seed: 42);

//var today = new DateTime(2026, 3, 15);


// ==================================================
// Q01 - Students not logged in for 30 days
// ==================================================

//var notLoggedForThirtyDays = db.StudentList
//    .SelectMany(student => student.Enrollments)
//    .Where(enrollment => enrollment.EnrolledAtUtc.Year == 2025)
//    .Where(enrollment =>
//        enrollment.Student.User.LastLoginAtUtc == null ||
//        enrollment.Student.User.LastLoginAtUtc <= today.AddDays(-30))
//    .OrderByDescending(enrollment =>
//        enrollment.Student.User.LastLoginAtUtc)
//    .Select(enrollment => new
//    {
//        StudentNumber = enrollment.Student.StudentNumber,

//        Name = enrollment.Student.User.FirstName + " " +
//               enrollment.Student.User.LastName,

//        LastLoginDays = enrollment.Student.User.LastLoginAtUtc.HasValue
//            ? (today - enrollment.Student.User.LastLoginAtUtc.Value).TotalDays
//            : (double?)null
//    })
//    .Distinct()
//    .Take(25);

//foreach (var student in notLoggedForThirtyDays)
//{
//    Console.WriteLine(
//        $"{student.StudentNumber} | {student.Name} | " +
//        $"Last login: {student.LastLoginDays?.ToString("F0") ?? "Never"} days");
//}


// ==================================================
// Q02 - Shortest lessons
// ==================================================

// var plan = db.CourseList
//     .Where(course => course.Code == "CS101")
//     .SelectMany(course => course.Modules)
//     .SelectMany(module => module.Lessons)
//     .Select(lesson => new
//     {
//         Module = lesson.Module,
//         Lesson = lesson,
//         Code = lesson.Module.Course.Code,
//         Minutes = lesson.EstimatedMinutes
//     })
//     .OrderBy(lesson => lesson.Minutes)
//     .Take(5);
//
// foreach (var lesson in plan)
// {
//     Console.WriteLine(
//         $"Course: {lesson.Code}, Minutes: {lesson.Minutes}");
// }


// ==================================================
// Q03 - Empty sections
// ==================================================

// var emptySections = db.SectionList
//     .Where(section => section.Term.TermCode == "2026-SPRING")
//     .Where(section => !section.Enrollments.Any())
//     .Select(section => new
//     {
//         Code = section.Course.Code,
//         Name = section.Course.Title,
//         Capacity = section.Capacity
//     });
//
// foreach (var section in emptySections)
// {
//     Console.WriteLine(
//         $"EMPTY-{section.Code} {section.Name} " +
//         $"(capacity {section.Capacity})");
// }


// ==================================================
// Q04 - Earliest hired instructors
// ==================================================

// var instructors = db.DepartmentList
//     .Where(department => department.Code == "SE")
//     .SelectMany(department => department.Instructors)
//     .OrderBy(instructor => instructor.HireDate)
//     .Select(instructor => new
//     {
//         Name = instructor.User.FirstName + " " +
//                instructor.User.LastName,
//         HireDate = instructor.HireDate,
//         Title = instructor.AcademicTitle
//     })
//     .Take(5);
//
// foreach (var instructor in instructors)
// {
//     Console.WriteLine(instructor);
// }


// ==================================================
// Q05 - Student weekly timetable
// ==================================================

// var timetable = db.StudentList
//     .Where(student => student.StudentNumber == "S202500108")
//     .SelectMany(student => student.Enrollments)
//     .Where(enrollment =>
//         enrollment.Section.Term.TermCode == "2026-SPRING")
//     .SelectMany(
//         enrollment => enrollment.Section.MeetingSlots,
//         (enrollment, meetingSlot) => new
//         {
//             Day = meetingSlot.DayCode,
//             StartTime = meetingSlot.StartTime,
//             EndTime = meetingSlot.EndTime,
//             CourseCode = enrollment.Section.Course.Code,
//             CourseName = enrollment.Section.Course.Title,
//             Location = enrollment.Section.Location
//         })
//     .OrderBy(lesson =>
//         lesson.Day == 'S' ? 0 :
//         lesson.Day == 'M' ? 1 :
//         lesson.Day == 'T' ? 2 :
//         lesson.Day == 'W' ? 3 :
//         lesson.Day == 'R' ? 4 :
//         lesson.Day == 'F' ? 5 : 6)
//     .ThenBy(lesson => lesson.StartTime);
//
// foreach (var lesson in timetable)
// {
//     Console.WriteLine(
//         $"{lesson.Day} {lesson.StartTime}-{lesson.EndTime} " +
//         $"{lesson.CourseCode} {lesson.CourseName} @ {lesson.Location}");
// }


// ==================================================
// Q06 - Instructor sections and fill percentage
// ==================================================

// var instructorSections = db.SectionInstructorList
//     .Where(sectionInstructor =>
//         sectionInstructor.Instructor.EmployeeNumber == "EMP-2015-1000" &&
//         sectionInstructor.Section.Term.TermCode == "2026-SPRING")
//     .Select(sectionInstructor => new
//     {
//         Section = sectionInstructor.Section,
//
//         Enrolled = sectionInstructor.Section.Enrollments
//             .Count(enrollment => enrollment.WaitlistPosition == null),
//
//         Capacity = sectionInstructor.Section.Capacity,
//
//         FillPercentage = sectionInstructor.Section.Capacity > 0
//             ? (double)sectionInstructor.Section.Enrollments
//                 .Count(enrollment => enrollment.WaitlistPosition == null)
//                 / sectionInstructor.Section.Capacity * 100
//             : 0,
//
//         WaitlistSize = sectionInstructor.Section.Enrollments
//             .Count(enrollment => enrollment.WaitlistPosition.HasValue)
//     })
//     .OrderByDescending(section => section.FillPercentage)
//     .ToList();
//
// foreach (var section in instructorSections)
// {
//     Console.WriteLine(
//         $"Section: {section.Section}, " +
//         $"Enrolled: {section.Enrolled}, " +
//         $"Capacity: {section.Capacity}, " +
//         $"Fill: {section.FillPercentage:F2}%, " +
//         $"Waitlist: {section.WaitlistSize}");
// }


// ==================================================
// Q07 - Payment methods statistics
// ==================================================

// var largestPayments = db.PaymentMethodList
//     .Select(paymentMethod => new
//     {
//         PaymentMethod = paymentMethod.Name,
//
//         TotalCollected = db.PaymentList
//             .Where(payment =>
//                 payment.PaymentMethodId == paymentMethod.Id)
//             .Sum(payment => (decimal?)payment.Amount) ?? 0m,
//
//         LargestPayment = db.PaymentList
//             .Where(payment =>
//                 payment.PaymentMethodId == paymentMethod.Id)
//             .Max(payment => (decimal?)payment.Amount) ?? 0m
//     })
//     .OrderByDescending(payment => payment.TotalCollected)
//     .ToList();
//
// foreach (var payment in largestPayments)
// {
//     Console.WriteLine(
//         $"{payment.PaymentMethod} | " +
//         $"{payment.TotalCollected:N0} EGP | " +
//         $"Largest: {payment.LargestPayment:N0}");
// }


// ==================================================
// Q08 - Instructors without sections
// ==================================================

// var availableInstructors = db.InstructorList
//     .Where(instructor => !db.SectionInstructorList
//         .Any(sectionInstructor =>
//             sectionInstructor.InstructorId == instructor.Id &&
//             sectionInstructor.Section.Term.TermCode == "2026-SPRING"))
//     .Select(instructor => new
//     {
//         Name = instructor.User.FirstName + " " +
//                instructor.User.LastName,
//         EmployeeNumber = instructor.EmployeeNumber
//     })
//     .ToList();
//
// foreach (var instructor in availableInstructors)
// {
//     Console.WriteLine(instructor);
// }


// ==================================================
// Q09 - Active courses
// ==================================================

// var activeCourses = db.CourseList
//     .Where(course => course.IsActive == true)
//     .Select(course => new
//     {
//         CourseName = course.Title,
//         CourseCode = course.Code
//     })
//     .Distinct()
//     .ToList();
//
// foreach (var course in activeCourses)
// {
//     Console.WriteLine(
//         $"Course Name: {course.CourseName}, " +
//         $"Course Code: {course.CourseCode}");
// }


// ==================================================
// Q10 - Waitlist promotion
// ==================================================

// var waitlist = db.SectionList
//     .Where(section => section.Term.TermCode == "2026-SPRING")
//     .Select(section => new
//     {
//         SectionCode = section.SectionCode,
//         Capacity = section.Capacity,
//
//         Enrolled = section.Enrollments
//             .Count(enrollment => enrollment.WaitlistPosition == null),
//
//         NextStudent = section.Enrollments
//             .Where(enrollment => enrollment.WaitlistPosition != null)
//             .OrderBy(enrollment => enrollment.WaitlistPosition)
//             .Select(enrollment => new
//             {
//                 Name = enrollment.Student.User.FirstName + " " +
//                        enrollment.Student.User.LastName,
//                 WaitlistPosition = enrollment.WaitlistPosition
//             })
//             .FirstOrDefault()
//     })
//     .Where(section => section.Enrolled < section.Capacity)
//     .ToList();
//
// foreach (var section in waitlist)
// {
//     if (section.NextStudent != null)
//     {
//         Console.WriteLine(
//             $"{section.SectionCode}: promote " +
//             $"{section.NextStudent.Name} " +
//             $"(waitlist #{section.NextStudent.WaitlistPosition})");
//     }
// }


// ==================================================
// Q11 - Student roster pagination
// ==================================================

// var roster = db.SectionList
//     .Where(section => section.SectionCode == "CS101-T6-S1")
//     .SelectMany(section => section.Enrollments)
//     .Where(enrollment => enrollment.WaitlistPosition == null)
//     .OrderBy(enrollment => enrollment.Student.User.LastName)
//     .ThenBy(enrollment => enrollment.Student.User.FirstName)
//     .Skip(10)
//     .Take(10)
//     .Select(enrollment => new
//     {
//         StudentNumber = enrollment.Student.StudentNumber,
//         FirstName = enrollment.Student.User.FirstName,
//         LastName = enrollment.Student.User.LastName
//     })
//     .ToList();
//
// foreach (var student in roster)
// {
//     Console.WriteLine(
//         $"{student.StudentNumber} - " +
//         $"{student.LastName}, {student.FirstName}");
// }


// ==================================================
// Q12 - Invoice details
// ==================================================

// var invoices = db.InvoiceList
//     .Where(invoice =>
//         invoice.InvoiceNumber == "INV-2026-SPRING-S202100014")
//     .Select(invoice => new
//     {
//         InvoiceNumber = invoice.InvoiceNumber,
//         TotalAmount = invoice.TotalAmount,
//         PaidAmount = invoice.PaidAmount,
//         RemainingAmount = invoice.TotalAmount - invoice.PaidAmount
//     });
//
// foreach (var invoice in invoices)
// {
//     Console.WriteLine(invoice);
// }


// ==================================================
// Q13 - Unpaid invoices
// ==================================================

// var unpaidInvoices = db.InvoiceList
//     .Where(invoice =>
//         invoice.TotalAmount - invoice.PaidAmount > 0)
//     .Select(invoice => new
//     {
//         FullName = invoice.Student.User.FirstName + " " +
//                    invoice.Student.User.LastName,
//         Email = invoice.Student.User.Email,
//         Remaining = invoice.TotalAmount - invoice.PaidAmount
//     })
//     .OrderByDescending(invoice => invoice.Remaining)
//     .Chunk(100)
//     .ToList();
//
// foreach (var batch in unpaidInvoices)
// {
//     foreach (var invoice in batch)
//     {
//         Console.WriteLine(
//             $"{invoice.FullName} | {invoice.Email} | " +
//             $"Notice: You owe {invoice.Remaining}");
//     }
// }


// ==================================================
// Q14 - Available courses and passed courses
// ==================================================

// var student = db.StudentList
//     .SingleOrDefault(student =>
//         student.StudentNumber == "S202400059");
//
// if (student != null)
// {
//     var passedCourseIds = student.Enrollments
//         .Where(enrollment =>
//             enrollment.FinalScore.HasValue &&
//             enrollment.FinalScore.Value >=
//                 enrollment.Section.Course.PassingScore)
//         .Select(enrollment => enrollment.Section.CourseId)
//         .Distinct()
//         .ToList();
//
//     var passedCoursesCount = passedCourseIds.Count;
//
//     var availableCourses = student.Memberships
//         .SelectMany(membership =>
//             membership.Program.ProgramCourses)
//         .Where(programCourse =>
//             !passedCourseIds.Contains(programCourse.Course.Id))
//         .Where(programCourse =>
//             programCourse.Course.Prerequisites.All(prerequisite =>
//                 student.Enrollments.Any(enrollment =>
//                     enrollment.Section.CourseId ==
//                         prerequisite.PrerequisiteCourseId &&
//                     enrollment.FinalScore.HasValue &&
//                     enrollment.FinalScore.Value >=
//                         prerequisite.Course.PassingScore)))
//         .Select(programCourse => programCourse.Course.Code)
//         .Distinct()
//         .ToList();
//
//     var programName = student.Memberships
//         .Select(membership => membership.Program.Name)
//         .FirstOrDefault();
//
//     Console.WriteLine(
//         $"{programName}, passed {passedCoursesCount} courses");
//
//     Console.WriteLine(string.Join(", ", availableCourses));
// }


// ==================================================
// Q15 - At-risk students and absent courses
// ==================================================

// var atRiskStudents = db.StudentList
//     .Where(student => student.CurrentGpa < 2.0m)
//     .SelectMany(student => student.Invoices
//         .Where(invoice =>
//             invoice.Term.TermCode == "2026-SPRING")
//         .SelectMany(invoice => invoice.Term.Sections
//             .Where(section => section.Enrollments
//                 .Any(enrollment =>
//                     enrollment.AttendanceRecords.Any(record =>
//                         record.AttendanceStatus.Code == "ABSENT")))
//             .Select(section => new
//             {
//                 StudentId = student.StudentNumber,
//                 GPA = student.CurrentGpa,
//                 CourseCode = section.Course.Code
//             })));
//
// foreach (var item in atRiskStudents)
// {
//     Console.WriteLine(
//         $"{item.StudentId} {item.GPA} {item.CourseCode}");
// }


// ==================================================
// Q16 - Attendance statistics
// ==================================================

// var enrolledStudents = db.EnrollmentList
//     .Where(enrollment =>
//         enrollment.Section.Term.TermCode == "2025-SPRING" &&
//         enrollment.AttendanceRecords.All(record =>
//             record.AttendanceStatus.Code == "PRESENT") &&
//         !enrollment.AttendanceRecords.Any(record =>
//             record.AttendanceStatus.Code == "LATE"))
//     .Select(enrollment => new
//     {
//         StudentId = enrollment.Student.StudentNumber,
//         CourseCode = enrollment.Section.Course.Code,
//         Sessions = enrollment.AttendanceRecords.Count()
//     });
//
// foreach (var enrollment in enrolledStudents)
// {
//     Console.WriteLine(
//         $"{enrollment.StudentId} {enrollment.CourseCode} " +
//         $"({enrollment.Sessions} sessions)");
// }