using Autodesk.AutoCAD.DatabaseServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class ListPozData: LinearPozData
    {
        public ListPozData(string marka, string markaSpec, string standart, string naimenovanie, string material, string materialStandart, float massa) : base(marka,markaSpec,standart,naimenovanie,material,materialStandart,massa)
        {
            //"МЛ;Лист -;ГОСТ 19903-2015;C245;ГОСТ 27772-88;(0,4:3.14);(0,45:3.5325);(0,5:3.925);(0,55:4.3175)
        }

        public  override string SpecString
        {
            get { return this.specString; }
            set
            {
                this.specString = $"{this.Naimenovanie}{this.MarkaSpec}/{this.Material}";
                this.pozType = "Металлопрокат листовой";
            }
        }

    }
}
