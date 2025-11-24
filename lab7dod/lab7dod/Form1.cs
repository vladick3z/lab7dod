using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace lab7dod

{
    public partial class Form1 : Form
    {
        public static string newline = "\r";
        public static string sumText = "";
        public static string planText = "";
        public static int j = 1;

        public Form1()
        {
            InitializeComponent();
        }

        // ============================================================
        //  ООП КЛАСИ
        // ============================================================

        // ---- Абстракція + Інкапсуляція ----
        public abstract class Transport
        {
            private string model;
            public string Model
            {
                get { return model; }
                set
                {
                    if (value.Length < 2)
                        throw new Exception("Назва моделі занадто коротка!");
                    model = value;
                }
            }

            public int Year { get; set; }

            public Transport(string model, int year)
            {
                Model = model;
                Year = year;
            }

            public abstract void Move();  // абстрактний метод

            public virtual void Info()     // віртуальний метод
            {
                Form1.sumText += $"{Form1.j}. Info() базового класу Transport{Form1.newline}";
                Form1.j++;
            }
        }

        // ---- Успадкування + Поліморфізм ----
        public class Car : Transport
        {
            public int Doors { get; set; }
            public Car(string model, int year, int doors) : base(model, year)
            {
                Doors = doors;
            }

            public override void Move()
            {
                Form1.sumText += $"{Form1.j}. Авто {Model} поїхало дорогою{Form1.newline}";
                Form1.j++;
            }

            public override void Info()
            {
                Form1.sumText += $"{Form1.j}. Автомобіль: {Model}, рік {Year}, дверей: {Doors}{Form1.newline}";
                Form1.j++;
            }
        }

        public class Motorcycle : Transport
        {
            public Motorcycle(string model, int year) : base(model, year) { }

            public override void Move()
            {
                Form1.sumText += $"{Form1.j}. Мотоцикл {Model} мчить на двох колесах{Form1.newline}";
                Form1.j++;
            }

            // Info() успадкований без override
        }

        // ---- Інтерфейс ----
        public interface IRefuelable
        {
            void Refuel(int amount);
        }

        // ---- Перевантаження ----
        public class ElectricCar : Transport, IRefuelable
        {
            public int Battery { get; set; }
            public ElectricCar(string model, int year, int battery) : base(model, year)
            {
                Battery = battery;
            }

            public override void Move()
            {
                Form1.sumText += $"{Form1.j}. Електромобіль {Model} тихо рухається{Form1.newline}";
                Form1.j++;
            }

            public void Refuel(int percent)
            {
                Battery += percent;
                if (Battery > 100) Battery = 100;

                Form1.sumText += $"{Form1.j}. Заряд збільшено до {Battery}%{Form1.newline}";
                Form1.j++;
            }

            // Перевантажений метод
            public void Refuel(int percent, bool fast)
            {
                Battery += fast ? percent * 2 : percent;
                if (Battery > 100) Battery = 100;

                Form1.sumText += $"{Form1.j}. Швидка зарядка → {Battery}%{Form1.newline}";
                Form1.j++;
            }
        }

        // ---- Композиція ----
        public class Driver
        {
            public string Name { get; set; }
            public Transport Vehicle { get; set; }

            public Driver(string name, Transport vehicle)
            {
                Name = name;
                Vehicle = vehicle;
            }

            public void Drive()
            {
                Form1.sumText += $"{Form1.j}. Водій {Name} керує транспортом {Vehicle.Model}{Form1.newline}";
                Form1.j++;

                Vehicle.Info();
                Vehicle.Move();
            }
        }

        // ============================================================
        // КНОПКА START
        // ============================================================

        private void button1_Click(object sender, EventArgs e)
        {
            sumText = "";
            planText = "";
            j = 1;

            int i = 1;

            sumText += "ПОЧАТОК РОБОТИ" + newline;

            // План
            planText += $"{i++}. Створити список транспорту (поліморфізм){newline}";
            planText += $"{i++}. Викликати Info() і Move() для кожного{newline}";
            planText += $"{i++}. Продемонструвати електромобіль і перевантаження Refuel(){newline}";
            planText += $"{i++}. Показати композицію Driver → Transport{newline}";

            // Поліморфізм
            List<Transport> list = new List<Transport>()
            {
                new Car("BMW M5", 2020, 4),
                new Motorcycle("Yamaha R6", 2018),
                new ElectricCar("Tesla S", 2023, 75)
            };

            foreach (var t in list)
            {
                t.Info();
                t.Move();
            }

            // Інтерфейс + перевантаження
            ElectricCar tesla = new ElectricCar("Tesla Model 3", 2022, 40);
            tesla.Refuel(20);
            tesla.Refuel(10, true);

            // Композиція
            Driver d = new Driver("Іван", new Car("Audi A6", 2019, 4));
            d.Drive();

            label1.Text = planText;
            label2.Text = sumText;
        }

        // ============================================================
        // КНОПКА EXIT
        // ============================================================

       

        private void button2_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
