using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class Pozition
    {
        // Класс позиции (арматура, погонажный металопрокат, листовой металопрокат, гидроизоляция, и.т.п.

        protected string marka;
        protected PozitionData pozitionData; // Данные из сортамента
        protected uint[] size; // Размеры позиции
        protected float massa; // Если штучная то масса 1 шт если позиция в п.м. или в м2 то масса 1 п.м.  или м2
        protected bool isVedomostDetaley; // Если позиция в ведомости деталей то true 
        protected bool isPieceItem; // Если штучная - true если поз в пог метрах то false, 
        protected bool isMultiple; // если true то количество умножается на коэффициет для нескольких слоев (гнутые и стальные позиции не умножаются) Умножаются только прямые арматурные позиции
        private uint count; // Количество  Если поз в пог метрах то count =1
        public uint pozitionGradeLevel;
        public static char[] armGradeList = new char[] { '_', 'П', 'Г', 'Х', 'X', 'Р', 'P', 'Т', 'T' };// Порядок сортировки арматурных позиций

        //private string linearPozCategory;  // Вид линейной позиции Например "Арматура", "Металлопрокат", "Гидроизоляция", и.т.п.
        private bool isDetal; // true если позиция должна быть в списке деталей в спецификации.
        private bool isVRS; // true если позиция должна быть включена в ВРС.

        public Pozition(string marka, PozitionData pozitionData, uint[] size, bool isVedomostDetaley, bool isPieceItem, uint count)
        // Конструктор позиции из отдельных данных
        {
            this.Marka = marka;
            this.PozitionData = pozitionData;
            this.IsPieceItem = isPieceItem;
            this.IsVedomostDetaley = isVedomostDetaley;
            this.IsMultiple = true;
            if (size != null && size.Length == 1) // Линейная позиция
            {
                if (!this.IsPieceItem)  // Если позиция в погонных метрах то общая длина = длина * количество, а количество =1
                {
                    this.Size = new uint[] { size[0] * count };
                    this.Count = 1;
                    this.Massa = pozitionData.Massa; // Если позиция в погонных метрах то масса равна массе 1 пог метра
                }
                else// Если позиция штучная то длина = длина, а количество =count
                {
                    this.Size = new uint[] { size[0] };
                    this.Count = count;
                    this.Massa = pozitionData.Massa * this.Size[0]; // Если позиция штучная то масса равна массе 1 пог метра * длинну позиции
                }

            }
            else
            {
                if (size != null && size.Length == 2) // Листовая позиция
                {
                    if (!this.IsPieceItem)  // Если позиция в квадратных метрах то общая площадь = длина * ширина * количество, а количество =1
                    {
                        this.Size = new uint[] { size[0] * size[1] * count };
                        this.Count = 1;
                        this.Massa = pozitionData.Massa; // Если позиция в квадратных метрах то масса равна массе 1 квадратного метра
                    }
                    else// Если позиция штучная то длина = длина, ширина = ширина а количество =count
                    {
                        this.Size = new uint[] { size[0] , size[1]};
                        this.Count = count;
                        this.Massa = pozitionData.Massa * this.Size[0] * this.Size[1]; // Если позиция штучная то масса равна массе 1 пог метра * длинну позиции
                    }
                }

            }

            //this.linearPozGradeLevel = Functions.Functions.ArmGetGradeLevel(this.Marka, this.linearPozData.Marka, this.IsMetrPogony, armGradeList);// число для сортировки позиций в спецификации
        }




        #region Setters and Getters

        public string Marka
        { get { return this.marka; } set { this.marka = value; } }

        public PozitionData PozitionData { get { return this.pozitionData; } set { this.pozitionData = value; } }
        public uint[] Size { get { return this.size; } set { this.size = value; } }
        public float Massa
        {
            get { return this.massa; }
            set
            {
                this.massa = value;
            }
        }
        public bool IsVedomostDetaley { get { return this.isVedomostDetaley; } set { this.isVedomostDetaley = value; } }
        public bool IsPieceItem { get { return this.isPieceItem; } set { this.isPieceItem = value; } }
        public bool IsMultiple { get { return this.isMultiple; } set { this.isMultiple = value; } }
        public uint Count { get { return this.count; } set { this.count = value; } }

        public uint LinearPozGradeLevel
        { get { return this.pozitionGradeLevel; } set { this.pozitionGradeLevel = value; } }

        #endregion Setters and Getters

    }
}
