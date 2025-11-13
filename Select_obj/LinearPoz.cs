using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class LinearPoz
    {
        // Класс линейной позиции (арматура, погонажный металопрокат, гидроизоляция, и.т.п.

        protected string marka;
        protected LinearPozData linearPozData; // Данные из сортамента
        protected uint length;
        protected float massa; // если позиция в п.м. то масса 1 п.м. Если штучная то масса 1 шт
        protected bool isVedomostDetaley; // Если позиция в ведомости деталей то true 
        protected bool isMetrPogon; // если поз в пог метрах то true, Если штучная - false
        protected bool isMultiple; // если true то количество умножается на коэффициет для нескольких слоев (гнутые позиции не умножаются)
        private uint count; // Количество  Если поз в пог метрах то count =1
        public uint linearPozGradeLevel;
        public static char[] armGradeList = new char[] { '_', 'П', 'Г', 'Х', 'X', 'Р', 'P', 'Т', 'T' };// Порядок сортировки позиций

        private string linearPozCategory;  // Вид линейной позиции Например "Арматура", "Металлопрокат", "Гидроизоляция", и.т.п.
        private bool isDetal; // true если позиция должна быть в списке деталей в спецификации.
        private bool isVRS; // true если позиция должна быть включена в ВРС.

        public LinearPoz(string marka, LinearPozData linearPozData, uint length, bool isVedomostDetaley, bool isMetrPogony, uint count)
        // Конструктор арматурной позиции из отдельных данных
        {
            this.Marka = marka;
            this.LinearPozData = linearPozData;
            this.IsMetrPogony = isMetrPogony;
            this.IsVedomostDetaley = isVedomostDetaley;
            this.IsMultiple = true;
            if (this.IsMetrPogony)  // Если позиция в погонных метрах то общая длина = длина * количество, а количество =1
            {
                this.Length = length * count;
                this.Count = 1;
            }
            else// Если позиция штучная то длина = длина, а количество =count
            {
                this.Length = length;
                this.Count = count;
            }
            if (this.IsMetrPogony)
                this.Massa = linearPozData.Massa; // Если позиция в погонных метрах то масса равна массе 1 пог метра
            else
            {
                this.Massa = linearPozData.Massa * this.Length; // Если позиция штучная то масса равна массе 1 пог метра * длинну позиции
            }
            //this.linearPozGradeLevel = Functions.Functions.ArmGetGradeLevel(this.Marka, this.linearPozData.Marka, this.IsMetrPogony, armGradeList);// число для сортировки позиций в спецификации
        }



        #region Setters and Getters

        public string Marka
        { get { return this.marka; } set { this.marka = value; } }

        public LinearPozData LinearPozData { get { return this.linearPozData; } set { this.linearPozData = value; } }
        public uint Length { get { return this.length; } set { this.length = value; } }
        public float Massa
        {
            get { return this.massa; }
            set
            {
                this.massa = value;
            }
        }
        public bool IsVedomostDetaley { get { return this.isVedomostDetaley; } set { this.isVedomostDetaley = value; } }
        public bool IsMetrPogony { get { return this.isMetrPogon; } set { this.isMetrPogon = value; } }
        public bool IsMultiple { get { return this.isMultiple; } set { this.isMultiple = value; } }
        public uint Count { get { return this.count; } set { this.count = value; } }

        public uint LinearPozGradeLevel
        { get { return this.linearPozGradeLevel; } set { this.linearPozGradeLevel = value; } }

        #endregion Setters and Getters

    }
}
