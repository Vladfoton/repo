using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class Sortament
    {
        private Dictionary<string, PozitionData> linerSortament = new Dictionary<string, PozitionData>();

        public Sortament()
            {
            
            }

        public PozitionData GetData(string marka)
        {
            if(this.LinerSortament.ContainsKey(marka)) return linerSortament[marka];
            else return null;
        }


        public void AddPozitionData(string stringData)
        {// Функция добавления данных в сортамент
            // "МУ;Металопрокат;Уголок L;ГОСТ 8509-93;C245;ГОСТ 27772-88;(20х3:0.88);(25х3:1.12);(25х4:1.45);(30х3:1.36);(30х4:1.78);(35х4:2.09);(35х5:2.57);(40х3:1.84);(40х4:2.42);(40х5:2.97)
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
                        bool rez = Messages.Message.MessageBoxNoExitReturn($"\nПри формировании сортамента обнаружены одинаковые марки {prefix + marka}. \nСтарые данные: Марка {linerSortament[prefix + marka].Marka} Стандарт {linerSortament[prefix + marka].Standart} Наименование {linerSortament[prefix + marka].Naimenovanie} Материал {linerSortament[prefix + marka].Material} Стандарт на материал {linerSortament[prefix + marka].MaterialStandart} Масса {linerSortament[prefix + marka].Massa}. \nНовые данные: Марка {prefix + marka} Стандарт {standart} Наименование {naimenovanie} Материал {material} Стандарт на материал {materialStandart} Масса {massa1pm}. \n Данные будут переопределены", "Переопределение данных сортамента!");
                        if (rez)
                            this.linerSortament[prefix + marka] = new PozitionData(prefix + marka, marka, standart, naimenovanie, material, materialStandart, massa1pm); // Переопределение данных
                    }
                    else
                    {
                        this.linerSortament.Add(prefix + marka, new PozitionData(prefix + marka, marka, standart, naimenovanie, material, materialStandart, massa1pm));
                    }
                }
                else
                {
                    Messages.Message.MessageBoxAndExit($"\nВ строке {stringData} нераспознана масса элемента {prefix + marka}. Необходимо указать числовое значение. \n\n Данная позиция не будет добавлена в сортамент", "Неверные данные сортаменты!");

                }
            }
        }

      






        public Dictionary<string, PozitionData> LinerSortament
        {
            get { return this.linerSortament; }
            set { this.linerSortament = value; }
        }


        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\n\nДанные сортамента :");
            //sortedArmValues.Sort((p1, p2) => p1.armGradeLevel.CompareTo(p2.armGradeLevel));
            List<PozitionData> values = new List<PozitionData>(this.linerSortament.Values);
            values.Sort((p1, p2) => p1.pozType.CompareTo(p2.pozType));
            string currentPozType = values[0].pozType;
            ed.WriteMessage($"\n{currentPozType}");
            foreach (PozitionData linearPoz in values)
            {
                if (linearPoz.pozType != currentPozType)
                {
                    currentPozType = linearPoz.pozType;
                    ed.WriteMessage($"\n{currentPozType}");
                }

                    linearPoz.PrintData(ed);

            }
        }
    }
}
