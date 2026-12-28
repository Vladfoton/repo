using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using System.Collections.Generic;
using System.Linq;

namespace Select_obj
{
    public class Table_VRS
    {
        private Dictionary<ArmType, float> armtypeList;

        public Table_VRS(Transaction acTrans, Document acDoc, Database acCurDb, Editor ed, ConstrElement constrElement)
        {
            // Исходные данные для таблицы
            armtypeList = Functions.Functions.GetVrsColumnCount(constrElement);
        }

        public void PrintData(Editor ed)
        {
            foreach (var kvp in this.armtypeList)
            {
                ed.WriteMessage($"\nМарка {kvp.Key.Diametr}  {kvp.Key.Klass}    Масса  {kvp.Value}  ");
            }
        }
    }
}





