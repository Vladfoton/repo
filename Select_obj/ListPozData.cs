using Autodesk.AutoCAD.DatabaseServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class ListPozData: StellPozData
    {
        //Данные листовой стальной позиции
        private float thickness;//Толщина в мм
        private float massa1m2; // Масса 1 м2
        private const float density = 7850.0f;


        public ListPozData(float thickness)
        {
            this.Marka = Convert.ToString(thickness);
            this.Sufix = "Л";
            this.Standart = "ГОСТ 19903-2015";
            this.Naimenovanie = "Лист";
            this.thickness = thickness;
            this.Massa1m2 = thickness / 1000 * density;
        }
        public ListPozData(float thickness, string sufix, string standart, string naimenovanie)
        {
            this.Marka = Convert.ToString(thickness);
            this.Sufix = sufix;
            this.Standart = standart;
            this.Naimenovanie = naimenovanie;
            this.thickness = thickness;
            this.Massa1m2 = thickness / 1000 * density;
        }


        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            ListPozData other = (ListPozData)obj;
            return (this.Sufix == other.Sufix) && (this.Standart == other.Standart) && (this.Naimenovanie == other.Naimenovanie) && (Math.Abs(this.Massa1m2 - other.Massa1m2) < 0.000001)&& (Math.Abs(this.thickness - other.thickness) < 0.001);
        }

        public override int GetHashCode()
        {
            unchecked // Проверка переполнения
            {
                int hash = 17;
                hash = hash * 23 + this.Sufix.GetHashCode();
                hash = hash * 23 + this.Standart.GetHashCode();
                hash = hash * 23 + this.Naimenovanie.GetHashCode();
                hash = hash * 23 + this.Massa1m2.GetHashCode();
                hash = hash * 23 + this.Thickness.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(ListPozData left, ListPozData right)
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

        public static bool operator !=(ListPozData left, ListPozData right)
        {
            return !(left == right);
        }



        #region setters and getters


        public float Thickness
        { get { return this.thickness; } set { this.thickness = value; } }
        public float Massa1m2
        { get { return this.massa1m2; } set { this.massa1m2 = value; } }

        #endregion setters and getters
    }
}
