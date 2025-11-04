using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace l72
{ /* Програма ілюструє поняття ООП:
     *  - класи та конструктори;
     *  - властивості (інкапсуляція);
     *  - методи та їх перевизначення (override);
     *  - успадкування і поліморфізм.
     *
     * На основі базового класу Car створено клас-нащадок RB21.
     *
     * Клас Car має:
     *   - конструктор Car(string name, double massKg, double wheelR_m);
     *   - властивості: MassKg, WheelRadiusM, SpeedKph (protected set), State, Name;
     *   - методи: Accelerate(double seconds, double throttle),
     *             Drive(double seconds, double avgSpeedKph),
     *             Pit(double seconds, out double speedAfter).
     *
     * Клас RB21 (нащадок Car) має:
     *   - конструктор RB21(string, double, double);
     *   - перевизначені (override) методи Accelerate(double, double), Drive(double, double), Pit(double, out double),
     *     тобто з тими самими сигнатурами, що й у класі Car, і тому з модифікатором override.
     *
     * Кнопка Start (button1) виконує демонстрацію:
     *   1) створює об’єкти Car і RB21 (конструктори + успадкування);
     *   2) змінює властивості (State = Racing);
     *   3) викликає методи у базовому класі Car;
     *   4) викликає перевизначені (override) методи в RB21;
     *   5) демонструє поліморфізм: Car[] = { baseCar, rb21 } і один спільний виклик Drive(...).
     *
     * Кнопка Stop (button2) — закриття форми.
     */

    // Стан боліда 
    public enum CarState
    {
        OnGrid,   // на стартовій решітці
        Racing,   // гоночний темп
        Pitlane,  // піт-лейн
        Retired   // зійшов
    }

    public partial class Form1 : Form
    {
        
        public static string newline = "\r"; 
        public static string PlanText = "";
        public static string sumText = "";
        public static int j = 1; // лічильник записів у правому логу

        public Form1()
        {
            InitializeComponent();

         
            var logFont = new Font("Consolas", 8.25f);
            label1.Font = logFont; label1.AutoSize = false; label1.Padding = new Padding(4);
            label2.Font = logFont; label2.AutoSize = false; label2.Padding = new Padding(4);
        }

        //БАЗОВИЙ КЛАС: загальна поведінка для машин
        public class Car
        {
            // Інкапсульовані поля — доступ лише через властивості
            double massKg, wheelR_m, speedKph;
            CarState state;

            // Властивості: 
            public double MassKg { get => massKg; set => massKg = value < 0 ? 0 : value; }
            public double WheelRadiusM { get => wheelR_m; set => wheelR_m = value < 0 ? 0 : value; }
            public double SpeedKph { get => speedKph; protected set => speedKph = value < 0 ? 0 : value; }
            public CarState State { get => state; set => state = value; }
            public string Name { get; protected set; }

            // Конструктор: фіксуємо стартовий стан , пишемо рядок у правий лог
            public Car(string name, double massKg, double wheelR_m)
            {
                Name = name;
                MassKg = massKg;
                WheelRadiusM = wheelR_m;
                SpeedKph = 0;
                State = CarState.OnGrid;

                Form1.sumText += $"{Form1.j}. Виконано конструктор Car(string, double, double) класу Car" + Form1.newline;
                Form1.j++;
            }

            // Базове прискорення:"газ × час" → +швидкість
            public virtual double Accelerate(double seconds, double throttle)
            {
                double delta = throttle * seconds * 5; // демонстраційний коефіцієнт
                SpeedKph += delta;

                Form1.sumText += $"{Form1.j}. Виконано метод Accelerate(double, double) класу Car → v={SpeedKph:F1} kph" + Form1.newline;
                Form1.j++;
                return SpeedKph;
            }

            // Базовий проїзд ділянки: середня швидкість × час → відстань
            public virtual double Drive(double seconds, double avgSpeedKph)
            {
                double s = avgSpeedKph * (seconds / 3600.0);
                Form1.sumText += $"{Form1.j}. Виконано метод Drive(double, double) класу Car → s={s:F3} km" + Form1.newline;
                Form1.j++;
                return s;
            }

            // Піт-стоп: заїхали в піт-лейн, обмежили швидкість і повернули її через out
            public virtual void Pit(double seconds, out double speedAfter)
            {
                State = CarState.Pitlane;
                SpeedKph = 80;      // обмеження піт-лейну (демо)
                speedAfter = SpeedKph;

                Form1.sumText += $"{Form1.j}. Виконано метод Pit(double, out double) класу Car → v={speedAfter} kph" + Form1.newline;
                Form1.j++;

                State = CarState.Racing;
            }
        }

        //НАЩАДОК: RB21 з перевизначенням методів(override)
        public class RB21 : Car
        {
            public bool DRS { get; private set; } // «Drag Reduction System» на задньому крилі 

            public RB21(string name, double massKg, double wheelR_m)
                : base(name, massKg, wheelR_m)
            {
                Form1.sumText += $"{Form1.j}. Виконано конструктор RB21(string, double, double) класу RB21" + Form1.newline;
                Form1.j++;
            }

            // Перевизначення прискорення: якщо DRS увімкнено — додаємо умовний «буст»
            public override double Accelerate(double seconds, double throttle)
            {
                double boost = DRS ? 10 : 0; // для демонстрації
                double v = base.Accelerate(seconds, throttle) + boost;
                SpeedKph = v;

                Form1.sumText += $"{Form1.j}. Виконано метод Accelerate(double, double) (override) класу RB21 → DRS={(DRS ? "ON" : "OFF")}, v={SpeedKph:F1} kph" + Form1.newline;
                Form1.j++;

                DRS = !DRS; // чергуємо стан, щоб у логах було видно різницю
                return SpeedKph;
            }

            // Перевизначення проїзду: невелика поправка швидкості, коли DRS ON
            public override double Drive(double seconds, double avgSpeedKph)
            {
                double adj = DRS ? 1.05 : 1.0;
                double s = base.Drive(seconds, avgSpeedKph * adj);

                Form1.sumText += $"{Form1.j}. Виконано метод Drive(double, double) (override) класу RB21 → adj={adj:F2}" + Form1.newline;
                Form1.j++;
                return s;
            }

            // Перевизначення піта: суворіше обмеження швидкості для F1
            public override void Pit(double seconds, out double speedAfter)
            {
                base.Pit(seconds, out speedAfter);
                speedAfter = 60;   //обмеження траси строгіше
                SpeedKph = speedAfter;

                Form1.sumText += $"{Form1.j}. Виконано метод Pit(double, out double) (override) класу RB21 → v={speedAfter} kph" + Form1.newline;
                Form1.j++;
            }
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            // Скидаємо «план» і «трейс»
            PlanText = "Планується зробити:" + newline;
            sumText = "Початок роботи" + newline;
            j = 1;
            int i = 1;

            //Конструктори (створення об'єктів базового та похідного класів)
            PlanText += $"{i++}. [Конструктори] Створити екземпляри Car і RB21, викликавши конструктори з параметрами" + newline;

            Car baseCar = new Car("BaseCar", 800, 0.33);
            RB21 rb21 = new RB21("RB21", 798, 0.33);

            //Властивості (інкапсуляція): змінюємо стан через сетери
            PlanText += $"{i++}. [Властивості] Встановити властивість State = Racing для обох об'єктів" + newline;
            baseCar.State = CarState.Racing;
            rb21.State = CarState.Racing;

            //Методи базового класу Car
            PlanText += $"{i++}. [Методи] Викликати Accelerate(3, 0.8) для Car (база)" + newline;
            baseCar.Accelerate(3, 0.8);

            PlanText += $"{i++}. [Методи] Викликати Drive(10, 120) для Car (база)" + newline;
            baseCar.Drive(10, 120);

            PlanText += $"{i++}. [Методи] Викликати Pit(2, out v1) для Car (база)" + newline;
            baseCar.Pit(2, out double v1);

            //Перевизначення методів у RB21 (override)
            PlanText += $"{i++}. [Override] Викликати Accelerate(3, 0.8) для RB21 (override)" + newline;
            rb21.Accelerate(3, 0.8);

            PlanText += $"{i++}. [Override] Викликати Drive(10, 140) для RB21 (override)" + newline;
            rb21.Drive(10, 140);

            PlanText += $"{i++}. [Override] Викликати Pit(2, out v2) для RB21 (override)" + newline;
            rb21.Pit(2, out double v2);

            //Поліморфізм:базовий тип , різні реалізації
            PlanText += $"{i++}. [Поліморфізм] Car[] = {{ baseCar, rb21 }}; для кожного викликати Drive(6, 100)" + newline;
            Car[] grid = new Car[] { baseCar, rb21 };
            foreach (Car c in grid)
                c.Drive(6, 100);

            // Виводимо у мітки
            label1.Text = PlanText;
            label2.Text = sumText;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
