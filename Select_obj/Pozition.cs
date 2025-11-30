using Autodesk.AutoCAD.EditorInput;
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
        private uint square; // для нештучных листовых позиций подсчитываемых в м2
        protected float massa; // Если штучная то масса 1 шт если позиция в п.м. или в м2 то масса 1 п.м.  или м2
        protected bool isVedomostDetaley; // Если позиция в ведомости деталей то true 
        protected bool isPieceItem; // Если штучная - true если поз в пог метрах то false, 
        protected bool isMultiple; // если true то количество умножается на коэффициет для нескольких слоев (гнутые и стальные позиции не умножаются) Умножаются только прямые арматурные позиции
        private uint count; // Количество  Если поз в пог метрах то count =1
        public uint pozitionGradeLevel;
        public static char[] armGradeList = new char[] { '_', 'П', 'Г', 'Х', 'X', 'Р', 'P', 'Т', 'T' };// Порядок сортировки арматурных позиций

        //private string linearPozCategory;  // Вид линейной позиции Например "Арматура", "Металлопрокат", "Гидроизоляция", и.т.п.
        private bool isDetal; // true если поз-иция должна быть в списке деталей в спецификации.
        private bool isVRS; // true если позиция должна быть включена в ВРС.
        private string dataString;

        public Pozition(string marka, PozitionData pozitionData, uint[] size, bool isVedomostDetaley, bool isPieceItem, uint count)
        // Конструктор позиции из отдельных данных
        {
            this.Marka = marka;
            this.PozitionData = pozitionData;
            this.IsPieceItem = isPieceItem;
            this.IsVedomostDetaley = isVedomostDetaley;
            this.IsMultiple = true;
            if (size != null && this.PozitionData.sizeDimention == size.Length && this.PozitionData.sizeDimention == 1) // Линейная позиция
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
            else if (size != null && this.PozitionData.sizeDimention == size.Length && this.PozitionData.sizeDimention == 2) // Листовая позиция
                {
                    if (this.IsPieceItem)// Если позиция штучная то длина = длина, ширина = ширина а количество =count
                    {
                        this.Size = new uint[] { size[0], size[1] };
                        this.Count = count;
                        this.Massa = pozitionData.Massa * this.Size[0] * this.Size[1]; // Если позиция штучная то масса равна массе 1 пог метра * длинну * ширину позиции

                    }
                    else  // Если позиция в квадратных метрах то общая площадь = длина * ширина * количество, а количество =1 
                    {
                        this.Square = size[0] * size[1] * count;
                        this.Count = 1;
                        this.Massa = pozitionData.Massa; // Если позиция в квадратных метрах то масса равна массе 1 квадратного метра
                    }
                }
            // TODO добавить проверку соответсвия размерности данных в size и в pozitionData



            //this.linearPozGradeLevel = Functions.Functions.ArmGetGradeLevel(this.Marka, this.linearPozData.Marka, this.IsMetrPogony, armGradeList);// число для сортировки позиций в спецификации
        }




        #region Setters and Getters

        public string Marka
        { get { return this.marka; } set { this.marka = value; } }

        public PozitionData PozitionData { get { return this.pozitionData; } set { this.pozitionData = value; } }
        public uint[] Size { get { return this.size; } set { this.size = value; } }
        public uint Square { get { return this.square; } private set { this.square = value; } }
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

        public string DataString
        {
            get { return this.dataString; }

            private set
            {
                if (this.PozitionData.sizeDimention == 1)
                {
                    string sizestr = $"Длина: {this.Size[0].ToString()}";
                    this.dataString = $"\nМарка: {this.Marka}, Наименование {this.pozitionData.specString}, {sizestr}  Масса: {this.Massa}   Количество {this.Count} В ведомости деталей {this.IsVedomostDetaley}  Штучная позиция {this.IsPieceItem}";
                }
                else if (this.PozitionData.sizeDimention == 2)
                {
                    if (this.IsPieceItem)
                    {
                        string sizestr = $"Размеры: {this.Size[0].ToString()} х {this.Size[1].ToString()}";
                        this.dataString = $"\nМарка: {this.Marka}, Наименование {this.pozitionData.specString}, {sizestr}  Масса: {this.Massa}  Количество {this.Count} В ведомости деталей {this.IsVedomostDetaley} Штучная позиция {this.IsPieceItem}";
                    }
                    else 
                    {
                        string sizestr = $"Площадь: {this.Square}";
                        this.dataString = $"\nМарка: {this.Marka}, Наименование {this.pozitionData.specString}, Площадь: {this.Square}  Масса: {this.Massa}   Количество {this.Count} В ведомости деталей {this.IsVedomostDetaley} Штучная позиция {this.IsPieceItem}";
                    }
                }

            }
        }

        #endregion Setters and Getters

        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            Pozition other = (Pozition)obj;
            if(this.IsPieceItem == true)
                return (this.IsPieceItem == other.IsPieceItem) && (this.marka == other.marka) && (this.PozitionData == other.PozitionData) && (this.isMultiple == other.isMultiple) && (this.isVedomostDetaley == other.isVedomostDetaley)  && (Math.Abs(this.Massa - other.Massa)<0.00001) && Functions.Functions.CompareArrays(this.Size, other.Size);
            else 
                return (this.IsPieceItem == other.IsPieceItem) && (this.marka == other.marka) && (this.PozitionData == other.PozitionData) && (this.isMultiple == other.isMultiple) && (this.isVedomostDetaley == other.isVedomostDetaley) && (Math.Abs(this.Massa - other.Massa) < 0.00001);

        }

        public override int GetHashCode()
        {
            unchecked // Проверка переполнения
            {
                int hash = 17;
                hash = hash * 23 + this.IsPieceItem.GetHashCode();
                hash = hash * 23 + this.marka.GetHashCode();
                hash = hash * 23 + this.PozitionData.GetHashCode();
                hash = hash * 23 + this.isMultiple.GetHashCode();
                hash = hash * 23 + this.isVedomostDetaley.GetHashCode();
                hash = hash * 23 + this.Massa.GetHashCode();
                if(this.IsPieceItem) hash = hash * 23 + this.Size.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(Pozition left, Pozition right)
        {
            // Обработка null
            if (ReferenceEquals(left, null) && ReferenceEquals(right, null))
            {
                return true;
            }
            if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            {
                return false;
            }

            return left.Equals(right);
        }

        public static bool operator !=(Pozition left, Pozition right)
        {
            return !(left == right);
        }

        public static Pozition operator +(Pozition thisone, Pozition other)
        {
            if ((thisone != other) || other == null)
            {
                return thisone;
            }
            if (thisone.IsPieceItem)
            {
                uint rezult = thisone.count + other.count;
                thisone.count = rezult;

            }
            else
            {
                if (thisone.PozitionData.sizeDimention == 1)
                {
                    uint rezult = thisone.Size[0] + other.Size[0];
                    thisone.Size[0] = rezult;
                }
                else if(thisone.PozitionData.sizeDimention == 2)
                {
                    uint rezult = thisone.Square + other.Square;
                    thisone.Square = rezult;
                }
            }
            thisone.DataString = "";// Виртуальное присвоение для запуска settera
            return thisone;
        }

        public void PrintData(Editor ed)
        {
            ed.WriteMessage(this.DataString);
        }
    }
}
