namespace _2026_WpfApp5
{
    internal class Record
    {
        public Student selectedStudent { get; set; }
        public Course selectedCourse { get; set; }

        
        public bool Equals(Record record)
        {
            return selectedStudent.StudentId == record.selectedStudent.StudentId &&
                selectedCourse.CourseName == record.selectedCourse.CourseName;
        }

        public override string ToString()
        {
            return $"{selectedStudent.StudentName} / {selectedCourse.CourseName} {selectedCourse.Point} {selectedCourse.Tutor.TeacherName}";
        }
    }
}