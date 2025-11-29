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
        private bool isMultiple;//// если true то количество умножается на коэффициет property.multipleData для нескольких слоев арматуры (например гнутые позиции не умножаются)
        //  а простые не гнутые стержни умножаются 


        public static Detal Create(string marka, uint[] size, AcadDatabase db)
        {
            PozitionData pozData = RecognizeFunctions.GetPozitionData(marka, db);
            uint[] 
            if (RecognizeFunctions.GetPozitionData(marka, db) != null)
            {
                return new Detal(marka, RecognizeFunctions.GetPozitionData(marka, db), size);
            }
            else
            {
                Messages.Message.MessageBoxNoExit($"В марке {} распознана позиция \"{}\". Данной позиции нет в сортаменте. ", "Не распознана позиция");
            }

        }

        private Detal(string marka, PozitionData pozData, uint[] size)
        {   // Отдельная штучная позиция. Например П10-1, МД10-1, МЛ4х100х120
            this.Marka = marka;
            this.PozData = pozData;
            this.Size = size;
            if(size.Length==1) this.Massa = this.Size[0] * this.PozData.Massa / 1000; // Масса линейной позиции
            else this.Massa = this.Size[0] * this.Size[1] * this.PozData.Massa / 1000000; // Масса плоской позиции
            this.isVedomostDetaley = Regex.IsMatch(this.Marka, pattern);
            this.isMultiple = !Regex.IsMatch(marka, pattern)|| !(marka[0] == 'M') || !(marka[0] == 'М');
        }



        public string Marka
            { get { return this.marka; } set { this.marka = value; } }
        public uint[] Size
            { get { return this.size; } set { this.size = value; } }
        public float Massa
        { get { return this.massa; } set { this.massa = value; } }

        public PozitionData PozData
        {  get { return this.pozData;} 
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

        public void PrintData(Editor ed)
        {
            if (this.Size.Length == 1)
            {
                string size = $"Длинна: {this.Size[0]}";
            }
            else
            {
                string size = $"Размеры: {this.Size[0]} х {this.Size[1]}";
            }
            ed.WriteMessage($"\nМарка: {this.Marka}, Наименование {this.PozData.specString}, {size}  Масса: {this.Massa}  В ведомости деталей {this.IsVedomostDetaley}");
        }

    }
}
