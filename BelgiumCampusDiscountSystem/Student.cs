using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BelgiumCampusDiscountSystem
{
    public class Student
    {
        public string Fname { get; private set; }
        public string Lname { get; private set; }
        public bool IsResidenceStudent { get; private set; }
        public int YearsOnCampus { get; private set; }
        public decimal MonthlyAllowance { get; private set; }
        public double AverageMark { get; private set; }
        public bool QualifiesForDiscount { get; private set; }

        public Student(string fname, string lname, bool isResidenceStudent, int yearsOnCampus, decimal monthlyAllowance, double averageMark) 
        {
            Fname = fname;
            Lname = lname;
            IsResidenceStudent = isResidenceStudent;
            YearsOnCampus = yearsOnCampus;
            MonthlyAllowance = monthlyAllowance;
            AverageMark = averageMark;
            QualifiesForDiscount = false;
        }

        public void CheckDiscount()
        {
            QualifiesForDiscount = IsResidenceStudent &&
                                   YearsOnCampus >= 1 &&
                                   AverageMark >= 85 &&
                                   MonthlyAllowance <= 1000;
        }

        public override string ToString()
        {
            return $"Fullname: {Fname} {Lname} \n" +
                   $"Residence: {(IsResidenceStudent ? "Yes" : "No")}\n" +
                   $"Years on Campus: {YearsOnCampus}\n" +
                   $"Monthly Allowance: R{MonthlyAllowance}\n" +
                   $"Average Mark: {AverageMark}%\n" +
                   $"Qualifies for Discount: {(QualifiesForDiscount ? "Yes" : "No")}";
        }
    }
}
