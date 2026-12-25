using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class KarkasData
    {
        private string marka;
        private string oboznachenie;
        private string naimenovanie;
        private List<Armatura> armList = new List<Armatura>();
        public uint gradeLevel;
        private float massa;
        private static string[] karkasGradeList = new string[] { "_", "КП", "Кп", "KП", "Kп", "КР", "Кр", "KP", "Kp", "С", "C" };// Порядок сортировки каркасов

        public static KarkasData Create(Dictionary<string, string> blockAtrList, Dictionary<string, Dictionary<byte, ArmType>> armSortament)
        {
            string marka = blockAtrList["MARKA"];
            if (marka == null || marka == "") return null;
            string oboznachenie = blockAtrList["OBOZNACHENIE"];
            if (oboznachenie == null || oboznachenie == "") return null;
            string naimenovanie = blockAtrList["NAIMENOVANIE"];
            if (naimenovanie == null || naimenovanie == "") return null;
            blockAtrList.Remove("MARKA");
            blockAtrList.Remove("OBOZNACHENIE");
            blockAtrList.Remove("NAIMENOVANIE");

            List<Armatura> armList1 = new List<Armatura>();
            foreach (string stringData in blockAtrList.Values)
            {
                if (stringData != "" && stringData != null)
                {
                    Armatura arm = Armatura.Create(stringData, armSortament);
                    if (arm != null)
                    {
                        armList1.Add(arm);
                    }

                }
            }



            if (armList1 != null && armList1.Count > 0)
            {
                return new KarkasData(marka, oboznachenie, naimenovanie, armList1);
            }
            return null;

        }

        public KarkasData(string marka, string oboznachenie, string naimenovanie, List<Armatura> armList)
        {
            this.Marka = marka;
            this.Oboznachenie = oboznachenie;
            this.Naimenovanie = naimenovanie;
            this.ArmList = armList;
            this.gradeLevel = Functions.Functions.KarkasGetGradeLevel(marka,KarkasData.karkasGradeList);
            this.Massa = 0; // Фиктивное присвоение для запуска settera
        }


        #region setters and getters

        public string Marka
        { get { return this.marka; } set { this.marka = value; } }
        public string Oboznachenie
        { get { return this.oboznachenie; } set { this.oboznachenie = value; } }

        public string Naimenovanie
        { get { return this.naimenovanie; } set { this.naimenovanie = value; } }

        public uint GradeLevel
        { get { return this.gradeLevel; } set { this.gradeLevel = value; } }

        public List<Armatura> ArmList
        { get { return this.armList; } set { this.armList = value; } }

        public float Massa
        {
            get { return this.massa; }
            set
            {
                float massa = 0f;
                foreach (Armatura arm in this.armList)
                {
                    massa += arm.Massa * arm.Count * arm.Length/1000;
                }
                this.massa = massa;
            }
        }
        #endregion setters and getters

        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            KarkasData other = (KarkasData)obj;

            return (this.Marka == other.Marka) && (this.Oboznachenie == other.Oboznachenie) && (this.Naimenovanie == other.Naimenovanie) && Functions.Functions.KarkasCompareLists(this.armList, other.ArmList);
        }

        public override int GetHashCode()
        {
            unchecked // Проверка переполнения
            {
                int hash = 17;
                hash = hash * 23 + this.Marka.GetHashCode();
                hash = hash * 23 + this.Oboznachenie.GetHashCode();
                hash = hash * 23 + this.Naimenovanie.GetHashCode();
                foreach(Armatura arm in this.ArmList)
                    {
                    hash =hash * 23 + arm.GetHashCode();
                }
                return hash;
            }
        }
        public static bool operator == (KarkasData left, KarkasData right)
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

        public static bool operator !=(KarkasData left, KarkasData right)
        {
            return !(left == right);
        }

        public static KarkasData operator +(KarkasData thisone, KarkasData other)
        {
            if (thisone is null) return other;
            if (other is null) return thisone;

            List<Armatura> combinedArmList = new List<Armatura>();
            if (thisone.ArmList != null)
            {
                combinedArmList.AddRange(thisone.ArmList);
            }
            if (other.ArmList != null)
            {
                combinedArmList.AddRange(other.ArmList);
            }

            return new KarkasData(thisone.Marka, thisone.Oboznachenie, thisone.Naimenovanie, combinedArmList);
        }

    }
}
