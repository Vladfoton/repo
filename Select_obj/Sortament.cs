using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class Sortament
    {
        private Dictionary<string, LinearPozData> linerSortament = new Dictionary<string, LinearPozData>();
        private Dictionary<string, ListPozData> listSortament = new Dictionary<string, ListPozData>();


        public Sortament()
            {
            
            }


        public void AddLinearPozData(string stringData)
        {
            // "МУ;Уголок L;ГОСТ 8509-93;C245;ГОСТ 27772-88;(20х3:0.88);(25х3:1.12);(25х4:1.45);(30х3:1.36);(30х4:1.78);(35х4:2.09);(35х5:2.57);(40х3:1.84);(40х4:2.42);(40х5:2.97)
            string markaSpec = string.Empty;
            string[] stringParam = stringData.Split(';');
            string prefix = stringParam[0].Trim('_');
            string naimenovanie = stringParam[1];
            string standart = stringParam[2];
            string material = stringParam[3];
            string materialStandart = stringParam[4];
            for (int i = 5; i < stringParam.Length; i++)
            {
                string[] elemData = stringParam[i].Split(':');
                string marka = elemData[0].Trim("() ".ToCharArray());
                if(prefix=="") // Если позиция арматурная
                {
                    if (!char.IsDigit(marka[marka.Length-1]))
                    {
                        markaSpec = marka.Substring(0, marka.Length-1);
                    }
                    else
                    {
                        markaSpec = marka;
                    }
                }
                else
                {
                    markaSpec = marka; 
                }
                if (float.TryParse(elemData[1].Trim("() ".ToCharArray()), out float massa1pm))
                {
                    if (this.linerSortament.ContainsKey(prefix + marka))
                    {
                        this.linerSortament[prefix + marka] = new LinearPozData(prefix + marka, markaSpec, standart, naimenovanie, material, materialStandart, massa1pm); // Переопределение данных
                    }
                    else
                    {
                        this.linerSortament.Add(prefix + marka, new LinearPozData(prefix + marka, markaSpec, standart, naimenovanie, material, materialStandart, massa1pm));
                    }
                }
                else
                {
                    Messages.Message.MessageBoxAndExit($"\nВ строке {stringData} нераспознана масса элемента {prefix + marka}. Необходимо указать числовое значение. \n\n Данная позиция не будет добавлена в сортамент", "Неверные данные сортаменты!");

                }
            }
        }

        public void AddListPozData(string stringData)
        {
            // "МЛ;Лист -;ГОСТ 19903-2015;C245;ГОСТ 27772-88;(0,4:3.14);(0,45:3.5325);(0,5:3.925);(0,55:4.3175)
            string[] stringParam = stringData.Split(';');
            string prefix = stringParam[0].Trim('_');
            string naimenovanie = stringParam[1];
            string standart = stringParam[2];
            string material = stringParam[3];
            string materialStandart = stringParam[4];
            for (int i = 5; i < stringParam.Length; i++)
            {
                string[] elemData = stringParam[i].Split(':');
                string marka = elemData[0].Trim("() ".ToCharArray());
                if (float.TryParse(elemData[1].Trim("() ".ToCharArray()), out float massa1pm))
                {
                    if (this.linerSortament.ContainsKey(prefix + marka))
                    {
                        this.linerSortament[prefix + marka] = new ListPozData(prefix + marka, marka, standart, naimenovanie, material, materialStandart, massa1pm); // Переопределение данных
                    }
                    else
                    {
                        this.linerSortament.Add(prefix + marka, new ListPozData(prefix + marka, marka, standart, naimenovanie, material, materialStandart, massa1pm));
                    }
                }
                else
                {
                    Messages.Message.MessageBoxAndExit($"\nВ строке {stringData} нераспознана масса элемента {prefix + marka}. Необходимо указать числовое значение. \n\n Данная позиция не будет добавлена в сортамент", "Неверные данные сортаменты!");

                }
            }
        }




        public Dictionary<string, LinearPozData> LinerSortament
        {
            get { return this.linerSortament; }
            set { this.linerSortament = value; }
        }
        public Dictionary<string, ListPozData> ListSortament
        {
            get { return this.listSortament; }
            set { this.listSortament = value; }
        }

        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\n\nДанные сортамента :");
            ed.WriteMessage($"\n\nЛинейные позиции:");
            foreach (LinearPozData linearPoz in this.linerSortament.Values)
            {
                ed.WriteMessage($"\nМарка: {linearPoz.Marka}, Стандарт: {linearPoz.Standart}, Наименование: {linearPoz.SpecString},  Масса . {linearPoz.Massa} Материал {linearPoz.Material} Стандарт на материал {linearPoz.MaterialStandart}");
            }
            ed.WriteMessage($"\n\nПластинчатые позиции:");
            foreach (ListPozData listPoz in this.listSortament.Values)
            {
                ed.WriteMessage($"\nМарка: {listPoz.Marka}, Стандарт: {listPoz.Standart}, Наименование: {listPoz.SpecString},  Масса . {listPoz.Massa} Материал {listPoz.Material} Стандарт на материал {listPoz.MaterialStandart}");
            }
        //Марка: 6г, Стандарт: ГОСТ30240 - 2016, Наименование: А2406г А240, Масса . 0.222 Материал А240 Стандарт на материал ГОСТ30240-2016
        }

    }
}
