using Select_obj.Utils;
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
        private List<Armatura> armList = new List<Armatura>();
        private uint gradeLevel;
        private uint massa;

        public static KarkasData Create(Dictionary<string, string> blockAtrList, Dictionary<string, Dictionary<byte, ArmType>> armSortament)
        {
            string marka = blockAtrList["MARKA"];
            if (marka == null || marka == "") return null;
            string oboznachenie = blockAtrList["OBOZNACHENIE"];
            if (oboznachenie == null || oboznachenie == "") return null;
            string naimenovanie = blockAtrList["NAIMENOVANIE"];
            if (naimenovanie == null || naimenovanie == "") return null;
            if (blockAtrList.Remove("MARKA") && blockAtrList.Remove("OBOZNACHENIE") && blockAtrList.Remove("NAIMENOVANIE"))
            {
                private List<Armatura> armList = new List<Armatura>();
                foreach (string stringData in blockAtrList.Values)
                {
                    Armatura arm = Armatura.Create(stringData, armSortament);
                    if (arm != null)
                    {
                        armList.Add(arm);
                    }



                    else
                    {
                        return null;
                    }
                }

                if (armList != null && armList.Count > 0)
{
    return new KarkasData(marka, oboznachenie, naimenovanie, armList);
}
return null;

        }
}



        public KarkasData(string marka, string oboznachenie, string naimenovanie, List<Armatura> armList)
{
    this.Marka = marka;
    this.Oboznachenie = oboznachenie;
    this.Naimenovanie = naimenovanie;
    this.ArmList = armList;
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

        #endregion setters and getters



    }
}
