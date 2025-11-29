using Autodesk.AutoCAD.EditorInput;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj.Utils
{
    public class VedDetaley
    {
        private Dictionary<string, Detal> vedDetaley = new Dictionary<string, Detal>();

        public VedDetaley()
        {

        }

        public Detal GetData(string marka)
        {
            if (this.vedDetaley.ContainsKey(marka)) return this.vedDetaley[marka];
            else return null;
        }

        public void AddDetal(string marka, uint[] size, Sortament sortament)
        {
            
            Detal detal = Detal.Create(marka, size, sortament);
            if (detal != null)
            {
                if (this.vedDetaley.ContainsKey(marka))
                {
                    if (detal != this.vedDetaley[marka])
                    {
                        if(Messages.Message.MessageBoxNoExitReturn($"В ведомости деталей уже есть марка {marka}.\n {this.vedDetaley[marka].DataString} \n Новые данные {detal.DataString}\n","Переопределение марки в ведомости деталей"))
                        {
                            this.vedDetaley[marka] = detal;
                        }
                    }
                }
                else
                {
                    this.vedDetaley.Add(marka, detal);
                }
            }
            

        }


        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\n\nДанные ведомости деталей :");

            foreach (Detal detal in this.vedDetaley.Values)
            {

                    ed.WriteMessage($"\n{detal.DataString}");
                }

            
        }
    }
}
