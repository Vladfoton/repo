using Autodesk.AutoCAD.EditorInput;
using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class PozitionData
    {
        protected string marka; // Марка типоразмера на выноске Например 10, 12г, МЛ10, МШ12, МУ75х6, и.т.п.
        protected string markaSpec; // Марка типоразмера в спецификации Например 10, L75x6, [10, I24, и т.п.
        protected string standart;  // Стандарт на позицию Например ГОСТ13098-2014
        protected string naimenovanie; // Наименование в спецификации Например %%c, Двутавр, Швеллер, Уголок
        protected string material;  // Материал позиции Например  А500С, А240, С245, Ст3пс, и т.п.
        protected string materialStandart; // Стандарт на материал
        protected float massa; // масса 1м.п.
        public string specString; // Строка наименование в спецификации
        public string pozType; // Тип позиции Например "Арматура", "Металопрокат", "Прочее"
        public byte sizeDimention; // для линейных объектов ==1 для листовых 2 для объемных 3
        


        public PozitionData(string marka, string markaSpec, string standart, string naimenovanie, string material, string materialStandart, float massa)
        {
            // Конструктор
            this.Marka = marka;
            this.MarkaSpec = markaSpec;
            this.Standart = standart;
            this.Naimenovanie = naimenovanie;
            this.Material = material;
            this.MaterialStandart = materialStandart;
            this.Massa = massa;
            this.SpecString = "";// Виртуальное присвоение для запуска settera

        }

        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\nМарка: {this.Marka}, Стандарт: {this.Standart}, Наименование: {this.SpecString},  Масса . {this.Massa} Материал {this.Material} Стандарт на материал {this.MaterialStandart} Тип {this.pozType}");
        }

        #region Сравнения и операции
        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            PozitionData other = (PozitionData)obj;
            return (this.Marka == other.Marka) && (this.MarkaSpec == other.MarkaSpec) && (this.Standart == other.Standart) && (this.Naimenovanie == other.Naimenovanie) && (this.Material == other.Material) && (this.MaterialStandart == other.MaterialStandart) && (Math.Abs(this.Massa - other.Massa) < 0.000001);
        }

        public override int GetHashCode()
        {
            unchecked // Проверка переполнения
            {
                int hash = 17;
                hash = hash * 23 + this.Marka.GetHashCode();
                hash = hash * 23 + this.MarkaSpec.GetHashCode();
                hash = hash * 23 + this.Standart.GetHashCode();
                hash = hash * 23 + this.Naimenovanie.GetHashCode();
                hash = hash * 23 + this.Material.GetHashCode();
                hash = hash * 23 + this.MaterialStandart.GetHashCode();
                hash = hash * 23 + this.Massa.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(PozitionData left, PozitionData right)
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

        public static bool operator !=(PozitionData left, PozitionData right)
        {
            return !(left == right);
        }
        #endregion Сравнения и операции


        #region setters and getters

        public string Marka
        { get { return this.marka; } private set { this.marka = value; } }
        public string MarkaSpec
        { get { return this.markaSpec; } private set { this.markaSpec = value; } }
        public string Standart
        { get { return this.standart; } private set { this.standart = value; } }
        public string Naimenovanie
        { get { return this.naimenovanie; } private set { this.naimenovanie = value; } }
        public string Material
        { get { return this.material; } private set { this.material = value; }  }
        public string MaterialStandart
        { get { return this.materialStandart; } private set { this.materialStandart = value; } }

        public float Massa
        { get { return this.massa; } private set { this.massa = value; } }

        public virtual string SpecString
        {
            get { return this.specString; }
            set
            {
                if (Char.IsDigit(this.Marka[0])) // Если первый символ марки число (т.е. это арматурная позиция)
                {
                    this.specString = $"{this.Naimenovanie}{this.MarkaSpec} {this.Material}";
                    this.pozType = "Арматура";
                    this.sizeDimention = 1;
                }
                else if (this.Marka[0] == 'M' || this.Marka[0] == 'М')// Если первый символ марки М (т.е. это металлопрокат)
                {
                    this.specString = $"{this.Naimenovanie}{this.MarkaSpec}/{this.Material}";
                    if (this.Marka[1] == 'Л')
                    {

                        this.pozType = "Металлопрокат листовой";
                        this.sizeDimention = 2;
                    }
                    else
                    {
                        this.pozType = "Металлопрокат линейный";
                        this.sizeDimention = 1;
                    }
                }
                else // Прочее
                {
                    this.specString = $"{this.Naimenovanie}{this.MarkaSpec}";
                    this.pozType = "Прочее";
                }
            }
        }

        #endregion setters and getters


    }
}
