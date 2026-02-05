using System;
using System.IO;
namespace EduProApp
{
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string DirectionName { get; set; }
        public int DurationHours { get; set; }
        public DateTime StartDate { get; set; }
        public decimal Cost { get; set; }
        public decimal Discount { get; set; }
        public int GroupCapacity { get; set; }
        public int FreeSeats { get; set; }
        public string ImageFileName { get; set; }

        public string ImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(ImageFileName))
                    return null;

                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string path = Path.Combine(baseDir, "import", ImageFileName);

                if (File.Exists(path))
                {
                    return path;
                }

                return null;
            }
        }
        public decimal DiscountedCost => Cost * (1 - Discount / 100);
        public string RowBackground
        {
            get
            {
                if (Discount > 15)
                    return "#FFD700";
                if (GroupCapacity > 0 && FreeSeats > 0)
                {
                    double percentLeft = (double)FreeSeats / GroupCapacity * 100;
                    if (percentLeft < 10)
                        return "#FFB6C1";
                }
                return FreeSeats == 0 ? "#EAEAEA" : "White";
            }
        }
        public string RowFontWeight
        {
            get
            {
                TimeSpan timeLeft = StartDate - DateTime.Now;
                if (timeLeft.TotalDays < 7 && timeLeft.TotalDays >= 0)
                    return "Bold";

                return "Normal";
            }
        }
        public string DateDisplay => StartDate.ToString("dd.MM.yyyy");
        public bool ShowDiscount => Discount > 0;
    }
}