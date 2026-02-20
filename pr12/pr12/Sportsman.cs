using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr12
{
    internal class Sportsman
    {
        public string lastName;
        public string firstName;
        public string patronymic;
        public string sport;
        public string gender;
        public DateTime birthDate;
        public int height;
        public double weight;

        public Sportsman()
        {
            lastName = "";
            firstName = "";
            patronymic = "";
            sport = "";
            gender = "М";
            birthDate = DateTime.Now;
            height = 175;
            weight = 70;
        }
        public int GetAge()
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age))
                age--;
            return age;
        }
        public string GetInfo()
        {
            return $"ФИО: {lastName} {firstName} {patronymic}\n" +
                   $"\nВид спорта: {sport}\n" +
                   $"\nПол: {gender}\n" +
                   $"\nДата рождения: {birthDate.ToShortDateString()}\n" +
                   $"\nВозраст: {GetAge()} лет\n" +
                   $"\nРост: {height} см\n" +
                   $"\nВес: {weight} кг\n" +
                   $"\nИдеальный вес (Брок): {IdealWeightBrock():F2} кг\n" +
                   $"\nИдеальный вес (Купер): {IdealWeightCooper():F2} кг";
        }
        public double IdealWeightBrock()
        {
            int age = GetAge();
            if (age < 40)
                return height - 110;
            else
                return height - 100;
        }
        public double IdealWeightCooper()
        {
            if (gender == "М")
                return (height * 4.0 / 2.54 - 128) * 0.453;
            else
                return (height * 3.5 / 2.54 - 108) * 0.453;
        }
        public double GetBMI()
        {
            double heightM = height / 100.0;
            return weight / (heightM * heightM);
        }

    }
}
