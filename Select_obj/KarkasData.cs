using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Select_obj
{
    public class KarkasData
    {
        private string marka;
        private string oboznachenie;
        private string naimenovanie;
        private List<Armatura> karkasData= new List<Armatura>();
        private uint gradeLevel;
    }


    public KarkasData() 
        { 

        }

        #region setters and getters

        public string Marka 
            { get { return this.marka; } set { this.marka = value; } }
        public string Oboznachenie
        { get { return this.oboznachenie; } set { this.oboznachenie = value; } }

        public string Naimenovanie
        { get { return this.naimenovanie; } set { this.naimenovanie = value; } }


    }
