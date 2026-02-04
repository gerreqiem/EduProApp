using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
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
        public double Discount { get; set; } 
        public int GroupCapacity { get; set; }
        public int FreeSeats { get; set; }
        public string ImageFileName { get; set; }
        public string ImagePath
        {
            get
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "import", ImageFileName ?? "");
                if (!string.IsNullOrEmpty(ImageFileName) && File.Exists(path))
                    return path;
                return "pack://application:,,,/Resources/placeholder.png";
            }
        }
        public SolidColorBrush RowBackground
        {
            get
            {
                if (Discount > 0.15)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFD700"));
                if (GroupCapacity > 0 && ((double)FreeSeats / GroupCapacity) < 0.1)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB6C1"));
                return Brushes.White;
            }
        }
        public FontWeight RowFontWeight =>
            (StartDate - DateTime.Now).TotalDays < 7 && (StartDate - DateTime.Now).TotalDays >= 0
            ? FontWeights.Bold : FontWeights.Normal;
    }
}