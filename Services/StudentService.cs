using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFormsApp1HostelEntryExitSystem.Data;
using WindowsFormsApp1HostelEntryExitSystem.Models;

namespace WindowsFormsApp1HostelEntryExitSystem.Services
{
    public class StudentService
    {
        private HostelDbContext db = new HostelDbContext();

        // ======= NAYA METHOD (Exit Transaction Record Save Karne Ke Liye) =======
        public bool AddExitRecord(ExitRecord record)
        {
            try
            {
                db.ExitRecords.Add(record);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Add Student
        public bool AddStudent(Student student)
        {
            var existingStudent = db.Students
                .FirstOrDefault(s =>
                    s.RegistrationNo == student.RegistrationNo);

            if (existingStudent != null)
            {
                return false;
            }

            db.Students.Add(student);
            db.SaveChanges();

            return true;
        }

        // Get All Students
        public List<Student> GetAllStudents()
        {
            return db.Students.ToList();
        }

        // Get Student By Id
        public Student GetStudentById(int id)
        {
            return db.Students
                .FirstOrDefault(s => s.StudentId == id);
        }

        // Get Student By Registration No
        public Student GetStudentByRegistrationNo(string regNo)
        {
            return db.Students
                .FirstOrDefault(s =>
                    s.RegistrationNo == regNo);
        }

        // Update Student
        public bool UpdateStudent(Student updatedStudent)
        {
            var student = db.Students
                .FirstOrDefault(s =>
                    s.StudentId == updatedStudent.StudentId);

            if (student == null)
            {
                return false;
            }

            student.RegistrationNo = updatedStudent.RegistrationNo;
            student.StudentName = updatedStudent.StudentName;
            student.Department = updatedStudent.Department;
            student.RoomNo = updatedStudent.RoomNo;
            student.PhoneNo = updatedStudent.PhoneNo;
            student.Status = updatedStudent.Status;

            db.SaveChanges();

            return true;
        }

        // Delete Student
        public bool DeleteStudent(int studentId)
        {
            var student = db.Students
                .FirstOrDefault(s =>
                    s.StudentId == studentId);

            if (student == null)
            {
                return false;
            }

            db.Students.Remove(student);
            db.SaveChanges();

            return true;
        }

        // Dashboard Statistics

        public int GetTotalStudents()
        {
            return db.Students.Count();
        }

        public int GetInsideStudents()
        {
            return db.Students
                .Count(s => s.Status == "Inside");
        }

        public int GetOutsideStudents()
        {
            return db.Students
                .Count(s => s.Status == "Outside");
        }
    }
}