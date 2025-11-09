using System;
using System.Runtime.CompilerServices;

namespace Select_obj
{
    public class ListPoz
    {
        private string marka; //Марка
        private ListPozData listPozData; //Данные из сортамента
        private uint width; // Размер 1 для штучных позиций, мм
        private uint height; // Размер 2 для штучных позиций, мм
        private float square; // Площадь для позиций в м2
        private bool isM2;  // Если поз. в м2 то true, если штучная то false
        private uint count; // Если поз. штучная то количество единиц, если в м2 то count =1


        public ListPoz (string marka, ListPozData listPozData, uint width, uint height, bool isM2, uint count )
        {
            this.Marka = marka;
            this.IsM2 = isM2;
            this.ListPozData = listPozData;
            if (isM2)
            {
                this.Square = width * height / 1000 / 1000; // Площадь в м2
                this.Count = 1;

            }
            else
            {
                this.Width = width;
                this.Height = height;
                this.Count = count;
            }
        }


        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            ListPoz other = (ListPoz)obj;
            if (this.IsM2)
            {
                return (this.IsM2 == other.IsM2) && (this.Marka == other.Marka) && (this.ListPozData == other.ListPozData);
            }
            else
            {
                return (this.IsM2 == other.IsM2) && (this.Marka == other.Marka) && (this.ListPozData == other.ListPozData) && (this.Width == other.Width) && (this.Height == other.Height);
            }
        }

        public override int GetHashCode()
        {
            unchecked // Проверка переполнения
            {
                int hash = 17;
                if (this.IsM2)
                {
                    hash = hash * 23 + this.IsM2.GetHashCode();
                    hash = hash * 23 + this.Marka.GetHashCode();
                    hash = hash * 23 + this.ListPozData.GetHashCode();

                }
                else
                {
                    hash = hash * 23 + this.IsM2.GetHashCode();
                    hash = hash * 23 + this.Marka.GetHashCode();
                    hash = hash * 23 + this.ListPozData.GetHashCode();
                    hash = hash * 23 + this.Width.GetHashCode();
                    hash = hash * 23 + this.Height.GetHashCode();

                }
                return hash;

            }
        }

        public static bool operator == (ListPoz left, ListPoz right)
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

        public static bool operator !=(ListPoz left, ListPoz right)
        {
            return !(left == right);
        }


        public static ListPoz operator +(ListPoz thisone, ListPoz other)
        {
            if ((thisone != other) || other == null)
            {
                return thisone;
            }
            if (thisone.IsM2)
            {
                float rezult = thisone.Square + other.Square;
                thisone.Square = rezult;
            }
            else
            {
                uint rezult = thisone.count + other.count;
                thisone.count = rezult;
            }
            return thisone;
        }




        #region setters and getters
        public string Marka
        { get { return this.marka; } set { this.marka = value; } }

        public ListPozData ListPozData
        { get { return this.listPozData; } set { this.listPozData = value; } }
        public uint Width
        { get { return this.width; } set { this.width = value; } }

        public uint Height
        { get { return this.height; } set { this.height = value; } }

        public float Square
        { get { return this.square; } set { this.square = value; }  }

        public bool IsM2
        { get { return this.isM2; } set { this.isM2 = value; } }
        public uint Count
        { get { return this.count; } set { this.count = value; } }

        #endregion setters and getters
    }
}
