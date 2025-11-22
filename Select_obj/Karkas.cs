using Autodesk.AutoCAD.EditorInput;
using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Select_obj
{
    public class Karkas
    {
        // Класс позиции каркаса или сетки (Элемент соостоящий из нескольких арматурных стержней)


        private uint length; // Длинна для каркасов в п.м. Если поз штучная то length = 1000
        private uint count; // Количество  Если поз в пог метрах то count =1
        private bool isMetrPogon; // если поз в пог метрах то true, Если штучная - false
        private KarkasData karkasData;


        public static Karkas Create(string stringData, AcadDatabase db)
        {
            string str1 = Convert.ToString(Regex.Match(stringData, AcadDatabase.patternKarkasPoz));
            bool isMetrPogon = false;
            if (str1 == "")
            {
                Messages.Message.MessageBoxNoExit($"Строка {stringData} не соответствует шаблону позиции каркаса. Данная позиция не будет добавлена в спецификацию", "Cтрока выноски не распознана!");
                return null;
            }
            uint len_num = 0;
            string lenString = Convert.ToString(Regex.Match(str1, @"(\-|\(L=)\d+")).Trim(@" -L=".ToCharArray());
            string marka = Convert.ToString(Regex.Match(str1, @"[КСKC][\w]*\d{1,2}")).Trim(@" ,\".ToCharArray());
            if (lenString != "" && UInt32.TryParse(lenString, out len_num))
            {
                if (len_num != 0 && len_num < AcadDatabase.minLenPoz)
                {
                    marka = marka + "-"+lenString;
                    isMetrPogon = false;
                }
                else
                {
                    isMetrPogon = true;
                }
            }

            if (!db.karkasList.ContainsKey(marka))
            {
                Messages.Message.MessageBoxNoExit($"В строке {stringData} распознана марка {marka}.\n Данная марка может быть каркасом, но в списке каркасов эта марка отсутствует.\n Возможно необходимо добавить этот каркас в список каркасов.\nДанная позиция не будет добавлена в спецификацию", "Ошибка создания позиции каркаса");
                return null; // Если эта позиция отсутствует в списке каркасов, то позиция создана небудет
            }

            uint count = RecognizeFunctions.GetCount(str1); // Распознавание количества с учетом префиксного множителя. Например для марка "2хКП1-2000, шаг 200, шт.10" количество будет 20шт
            if (count == 0)

            {
                Messages.Message.MessageBoxNoExit($"В строке {stringData} не распознано количество {count}.  Данная позиция не будет добавлена в спецификацию", "Ошибка создания позиции каркаса");
                return null; // Если количество равно 0 то позиция не создается
            }

            return new Karkas(db.karkasList[marka], len_num, count, isMetrPogon);
        }

        public Karkas(KarkasData karkasData, uint length, uint count, bool isMetrPogon)
        {
            this.KarkasData = karkasData;
            this.IsMetrPogon = isMetrPogon;
            //this.Length = length;
            //this.Count = count;
            if (this.IsMetrPogon)  // Если позиция в погонных метрах то общая длина = длина * количество, а количество =1
            {
                this.Length = length * count;
                this.Count = 1;
            }
            else// Если позиция штучная то длина = длина, а количество =count
            {
                this.Length = length;
                this.Count = count;
            }

        }

        #region setter and getters


        public uint Length
        {
            get { return this.length; }
            set { this.length = value; }
        }
        public uint Count
        {
            get { return this.count; }
            set { this.count = value; }
        }


        public bool IsMetrPogon
        {
            get { return this.isMetrPogon; }
            set { this.isMetrPogon = value; }
        }

        public KarkasData KarkasData
        {
            get { return this.karkasData; }
            set { this.karkasData = value; }    
        }

        #endregion setter and getters


        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            Karkas other = (Karkas)obj;
            return (this.KarkasData == other.KarkasData) && (this.isMetrPogon == other.isMetrPogon);
        }

        public override int GetHashCode()
        {
            unchecked // Проверка переполнения
            {
                int hash = 17;
                hash = hash * 23 + this.isMetrPogon.GetHashCode();
                hash = hash * 23 + this.KarkasData.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(Karkas left, Karkas right)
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

        public static bool operator !=(Karkas left, Karkas right)
        {
            return !(left == right);
        }

        public static Karkas operator +(Karkas thisone, Karkas other)
        {
            if ((thisone != other) || other == null)
            {
                return thisone;
            }
            if (thisone.IsMetrPogon)
            {
                uint rezult = thisone.length + other.length;
                thisone.length = rezult;
            }
            else
            {
                uint rezult = thisone.count + other.count;
                thisone.count = rezult;
            }
            return thisone;
        }


        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\n Марка: {this.KarkasData.Marka} Стандарт: {this.KarkasData.Oboznachenie} Длинна: {this.Length}   Количество {this.Count}  Масса {this.KarkasData.Massa} karkasGradeLevel : {this.KarkasData.gradeLevel}");

        }



    }
}