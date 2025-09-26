using System.Collections.Generic;

namespace Select_obj.Utils
{
    public class DatabaseProject
    {


        // Сортамент арматуры вида ("г": (10: ArmType))  ("sufix":(Диаметр: ArmType))
        public Dictionary<string, Dictionary<byte, ArmType>> armSortament = new Dictionary<string, Dictionary<byte, ArmType>>(); //сортамент арматуры 
        public DatabaseProject()
        {
            Dictionary<byte, ArmType> armlist = new Dictionary<byte, ArmType>();
            string aa = "г;А240;ГОСТ30240-2016;(4,0.099);(5,0.154);(6,0.222);(8,0.395);(10,0.617);(12,0.888);(14,1.208);(16,1.578);(18,1.998);(20,2.466);(22,2.984);(25,3.853);(28,4.834);(32,6.313);(36,7.99);(40,9.865)";
            string[] aaa = aa.Split(';');
            List<string> numbersList = new List<string>(aaa);
            string sufix = numbersList[0];
            string klass = numbersList[1];
            string standart = numbersList[2];
            numbersList.RemoveRange(0, 3);
            foreach (string elem in numbersList)
            {
                string[] bbb = elem.Split(',');
                string diametr = bbb[0].Trim(new char[] { '(', ')', ' ' });
                string massa = bbb[1].Trim(new char[] { '(', ')', ' ' });
                ArmType armtype = ArmType.Create(diametr, sufix, klass, standart, massa);
                armlist.Add(byte.Parse(diametr), armtype);
            }

            armSortament.Add(sufix, armlist);
        }
    }


}






