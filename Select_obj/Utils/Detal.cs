using Autodesk.AutoCAD.EditorInput;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Select_obj.Utils
{
    public class Detal
    {// Данные для элемета ведомости деталей
        private const string pattern = @"^[ПГХРXP]";// Шаблон для префиксов позиций которые добавляются в ведомость деталей
        private string marka; // Марка детали Например П10-1, МУ75х6-1
        private PozitionData pozData;
        private uint[] size;
        private float massa;
        private bool isVedomostDetaley; // Если позиция в ведомости деталей то true 
        private bool isMultiple;// если true то количество умножается на коэффициет property.multipleData для нескольких слоев арматуры (например гнутые позиции не умножаются)
                                //  а простые не гнутые стержни умножаются 
        private string dataString; // Строка с информацией о позиции

        public static Detal Create(string marka, uint[] size, Sortament sortament)
        {
            PozitionData pozData = RecognizeFunctions.GetPozitionData(marka, sortament);// Получение данных из сортамента

            if (pozData != null)
            {
                if (pozData.sizeDimention == size.Length)
                {
                    return new Detal(marka, pozData, size);
                }
                else
                {
                    Messages.Message.MessageBoxNoExit($"В марке {marka} не совпадает размерность.", "Некорректные размеры");
                    return null;
                }
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"В марке {marka} не распознана позиция. Данной позиции нет в сортаменте.", "Не распознана позиция");
                return null;
            }

        }

        private Detal(string marka, PozitionData pozData, uint[] size)
        {   // Отдельная штучная позиция. Например П10-1, МД10-1, МЛ4х100х120
            this.Marka = marka;
            this.PozData = pozData;
            this.Size = size;
            if (size.Length == 1) this.Massa = this.Size[0] * this.PozData.Massa / 1000; // Масса линейной позиции
            else this.Massa = this.Size[0] * this.Size[1] * this.PozData.Massa / 1000000; // Масса плоской позиции
            this.isVedomostDetaley = Regex.IsMatch(this.Marka, pattern);
            this.isMultiple = !Regex.IsMatch(marka, pattern) || !(marka[0] == 'M') || !(marka[0] == 'М');
            this.DataString = "";//Виртуальное присвоение для запуска settera
        }



        public string Marka
        { get { return this.marka; } set { this.marka = value; } }
        public uint[] Size
        { get { return this.size; } set { this.size = value; } }
        public float Massa
        { get { return this.massa; } set { this.massa = value; } }

        public PozitionData PozData
        {
            get { return this.pozData; }
            set
            {
                this.pozData = value;
            }
        }
        public bool IsVedomostDetaley
        {
            get { return this.isVedomostDetaley; }
        }

        public bool IsMultiple
        {
            get { return this.isMultiple; }
        }

        public string DataString
        {
            get { return this.dataString; }

            set
            {
                if (this.Size.Length == 1)
                {
                    string sizestr = $"Длинна: {this.Size[0].ToString()}";
                    this.dataString = $"\nМарка: {this.Marka}, Наименование {this.PozData.specString}, {sizestr}  Масса: {this.Massa}  В ведомости деталей {this.IsVedomostDetaley}";
                }
                else
                {
                    string sizestr = $"Размеры: {this.Size[0].ToString()} х {this.Size[1].ToString()}";
                    this.dataString = $"\nМарка: {this.Marka}, Наименование {this.PozData.specString}, {sizestr}  Масса: {this.Massa}  В ведомости деталей {this.IsVedomostDetaley}";
                }

            }
        }

        public override bool Equals(object obj)
        {
            // Проверка на null и на совпадение типов
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            Detal other = (Detal)obj;
            return (this.marka == other.marka) && (this.pozData == other.pozData) && (this.size == other.size) && (this.isMultiple == other.isMultiple) && (this.isVedomostDetaley == other.isVedomostDetaley);
        }

        public override int GetHashCode()
        {
            unchecked // Проверка переполнения
            {
                int hash = 17;
                hash = hash * 23 + this.marka.GetHashCode();
                hash = hash * 23 + this.pozData.GetHashCode();
                hash = hash * 23 + this.size.GetHashCode();
                hash = hash * 23 + this.isMultiple.GetHashCode();
                hash = hash * 23 + this.isVedomostDetaley.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(Detal left, Detal right)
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

        public static bool operator !=(Detal left, Detal right)
        {
            return !(left == right);
        }


        public void PrintData(Editor ed)
        {
            ed.WriteMessage(this.DataString);
        }

    }
}
