using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class StellPozData
    {
        //Данные погонной стальной позиции для сортамента
        protected string marka;
        protected string sufix;
        protected string standart;
        protected string naimenovanie;
        protected float massa1pm;


    public static StellPozData Create(string marka, string sufix, string standart, string  naimenovanie, string massa1pm)
        {
            float rezult;
            if(float.TryParse(massa1pm, out rezult) && marka!="" && sufix !="" && standart !="" && naimenovanie !="")
            {
                return new StellPozData(marka,sufix,standart,naimenovanie, rezult);

            }
            else
            {
                Messages.Message.MessageBoxNoExit($"В строке {massa1pm} не распознана масса. Необходимо задать дробное число с разделительной точкой.", "Неверно заданы параметры сортамента стальных конструкций");
                return null;
            }

        }

        public StellPozData()
        {

        }

    public StellPozData(string marka, string sufix, string standart, string naimenovanie, float massa1pm)
        {
            this.Marka = marka;
            this.Sufix = sufix;
            this.Standart = standart;
            this.Naimenovanie = naimenovanie;
            this.Massa1pm = massa1pm;

        }


        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            StellPozData other = (StellPozData)obj;
            return (this.Marka == other.Marka) && (this.Sufix == other.Sufix) && (this.Standart == other.Standart) && (this.Naimenovanie == other.Naimenovanie) && (Math.Abs(this.Massa1pm - other.Massa1pm) <0.000001);
        }

        public override int GetHashCode()
        {
            unchecked // Проверка переполнения
            {
                int hash = 17;
                hash = hash * 23 + this.Marka.GetHashCode();
                hash = hash * 23 + this.Sufix.GetHashCode();
                hash = hash * 23 + this.Standart.GetHashCode();
                hash = hash * 23 + this.Naimenovanie.GetHashCode();
                hash = hash * 23 + this.Massa1pm.GetHashCode();
                return hash;
            }
        }

        public static bool operator == (StellPozData left, StellPozData right)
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

        public static bool operator !=(StellPozData left, StellPozData right)
        {
            return !(left == right);
        }

        #region setters and getters

        public string Marka
            { get { return this.marka; } set { this.marka = value; } }
        public string Sufix
            { get { return this.sufix; } set { this.sufix = value; } }
        public string Standart
        { get { return this.standart; } set { this.standart = value; } }
        public string Naimenovanie
        { get { return this.naimenovanie;} set {  this.naimenovanie = value; } }
        public float Massa1pm
        {  get { return this.massa1pm;} set { this.massa1pm = value; } }

        #endregion setters and getters
    }



}
