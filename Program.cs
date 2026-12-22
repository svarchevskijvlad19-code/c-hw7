
// Завдання 1


//using System;

//namespace Task1
//{
//    class Money
//    {
//        private int whole;
//        private int cents;

//        public Money(int whole, int cents)
//        {
//            this.whole = whole;
//            this.cents = cents;
//            Normalize();
//        }

//        private void Normalize()
//        {
//            whole += cents / 100;
//            cents %= 100;

//            if (cents < 0)
//            {
//                whole--;
//                cents += 100;
//            }
//        }

//        public void SetWhole(int value)
//        {
//            whole = value;
//        }

//        public void SetCents(int value)
//        {
//            cents = value;
//            Normalize();
//        }

//        public void Show()
//        {
//            Console.WriteLine(whole + "," + cents.ToString("D2"));
//        }

//        public void Reduce(Money amount)
//        {
//            whole -= amount.whole;
//            cents -= amount.cents;
//            Normalize();
//        }
//    }

//    class Product
//    {
//        public string Name;
//        public Money Price;

//        public Product(string name, Money price)
//        {
//            Name = name;
//            Price = price;
//        }

//        public void ReducePrice(Money amount)
//        {
//            Price.Reduce(amount);
//        }

//        public void Show()
//        {
//            Console.Write(Name + ": ");
//            Price.Show();
//        }
//    }
//}

// Завдання 2


//using System;

//namespace Task2
//{
//    class Device
//    {
//        protected string name;
//        protected string description;

//        public Device(string name, string description)
//        {
//            this.name = name;
//            this.description = description;
//        }

//        public virtual void Sound()
//        {
//            Console.WriteLine("Звук пристрою");
//        }

//        public void Show()
//        {
//            Console.WriteLine("Назва: " + name);
//        }

//        public void Desc()
//        {
//            Console.WriteLine("Опис: " + description);
//        }
//    }

//    class Kettle : Device
//    {
//        public Kettle(string name, string description)
//            : base(name, description) { }

//        public override void Sound()
//        {
//            Console.WriteLine("Чайник: свистить");
//        }
//    }

//    class Microwave : Device
//    {
//        public Microwave(string name, string description)
//            : base(name, description) { }

//        public override void Sound()
//        {
//            Console.WriteLine("Мікрохвильовка: біп-біп");
//        }
//    }

//    class Car : Device
//    {
//        public Car(string name, string description)
//            : base(name, description) { }

//        public override void Sound()
//        {
//            Console.WriteLine("Автомобіль: бі-бі");
//        }
//    }

//    class Steamboat : Device
//    {
//        public Steamboat(string name, string description)
//            : base(name, description) { }

//        public override void Sound()
//        {
//            Console.WriteLine("Пароплав: ту-ту");
//        }
//    }
//}


// Завдання 3


//using System;

//namespace Task3
//{
//    class MusicalInstrument
//    {
//        protected string name;
//        protected string description;

//        public MusicalInstrument(string name, string description)
//        {
//            this.name = name;
//            this.description = description;
//        }

//        public virtual void Sound()
//        {
//            Console.WriteLine("Звук інструмента");
//        }

//        public void Show()
//        {
//            Console.WriteLine("Назва: " + name);
//        }

//        public void Desc()
//        {
//            Console.WriteLine("Опис: " + description);
//        }

//        public virtual void History()
//        {
//            Console.WriteLine("Історія інструмента");
//        }
//    }

//    class Violin : MusicalInstrument
//    {
//        public Violin(string name, string description)
//            : base(name, description) { }

//        public override void Sound()
//        {
//            Console.WriteLine("Скрипка: ля-ля-ля");
//        }

//        public override void History()
//        {
//            Console.WriteLine("Скрипка з'явилася в Італії у XVI столітті.");
//        }
//    }

//    class Trombone : MusicalInstrument
//    {
//        public Trombone(string name, string description)
//            : base(name, description) { }

//        public override void Sound()
//        {
//            Console.WriteLine("Тромбон: тру-у-у");
//        }

//        public override void History()
//        {
//            Console.WriteLine("Тромбон виник у XV столітті.");
//        }
//    }

//    class Ukulele : MusicalInstrument
//    {
//        public Ukulele(string name, string description)
//            : base(name, description) { }

//        public override void Sound()
//        {
//            Console.WriteLine("Укулеле: дзинь-дзинь");
//        }

//        public override void History()
//        {
//            Console.WriteLine("Укулеле з'явилося на Гаваях у XIX столітті.");
//        }
//    }

//    class Cello : MusicalInstrument
//    {
//        public Cello(string name, string description)
//            : base(name, description) { }

//        public override void Sound()
//        {
//            Console.WriteLine("Віолончель: бум-бум");
//        }

//        public override void History()
//        {
//            Console.WriteLine("Віолончель з'явилася в Італії у XVI столітті.");
//        }
//    }
//}


// Завдання 4


//using System;

//namespace Task4
//{
//    abstract class Worker
//    {
//        public abstract void Print();
//    }

//    class President : Worker
//    {
//        public override void Print()
//        {
//            Console.WriteLine("Президент керує компанією.");
//        }
//    }

//    class Security : Worker
//    {
//        public override void Print()
//        {
//            Console.WriteLine("Охоронець відповідає за безпеку.");
//        }
//    }

//    class Manager : Worker
//    {
//        public override void Print()
//        {
//            Console.WriteLine("Менеджер керує працівниками.");
//        }
//    }

//    class Engineer : Worker
//    {
//        public override void Print()
//        {
//            Console.WriteLine("Інженер розробляє та створює техніку.");
//        }
//    }
//}


// Завдання 5


//using System;

//namespace Task5
//{
//    class Course
//    {
//        public string Name;
//        public int Duration;

//        public Course(string name, int duration)
//        {
//            Name = name;
//            Duration = duration;
//        }

//        public override string ToString()
//        {
//            return "Курс: " + Name +
//                   ", тривалість: " + Duration + " годин";
//        }
//    }

//    class OnlineCourse : Course
//    {
//        public string Platform;

//        public OnlineCourse(string name, int duration, string platform)
//            : base(name, duration)
//        {
//            Platform = platform;
//        }

//        public override string ToString()
//        {
//            return base.ToString() +
//                   ", платформа: " + Platform;
//        }
//    }
//}


// Завдання 6


//using System;
//using System.Collections.Generic;

//namespace Task6
//{
//    abstract class Product
//    {
//        public string Name;
//        public double Price;

//        public Product(string name, double price)
//        {
//            Name = name;
//            Price = price;
//        }

//        public abstract void CalculateDiscount();
//    }

//    class Electronics : Product
//    {
//        public Electronics(string name, double price)
//            : base(name, price) { }

//        public override void CalculateDiscount()
//        {
//            double discount = Price * 0.10;

//            Console.WriteLine(Name +
//                ": знижка " + discount +
//                ", ціна після знижки " + (Price - discount));
//        }
//    }

//    class Furniture : Product
//    {
//        public Furniture(string name, double price)
//            : base(name, price) { }

//        public override void CalculateDiscount()
//        {
//            double discount = Price * 0.15;

//            Console.WriteLine(Name +
//                ": знижка " + discount +
//                ", ціна після знижки " + (Price - discount));
//        }
//    }
//}
