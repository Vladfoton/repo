using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class StellPozData
    {
        private string marka;
        private string sufix;
        private string standart;
        private string naimenovanie;
        private float massa1pm;






        #region setters and getters

        public string Marka
            { get { return this.marka; } set { this.marka = value; } }
        public string Sufix
            { get { return this.sufix; } set { this.sufix = value; } }
        public string Standart
            { get { return this.standart; } set { this.standart = value; }
        public string Naimenovanie
        { get { return this.naimenovanie;} set {  this.naimenovanie = value; } }
        public float Mssa1pm
        {  get { return this.massa1pm;} set { this.massa1pm = value; } }

        #endregion setters and getters
    }
}
