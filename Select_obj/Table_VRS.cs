using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;

namespace Select_obj
{
    public class Table_VRS
    {
        private Dictionary<ArmType, float> armtypeList;
        private string constrName;

        public Table_VRS(Transaction acTrans, Document acDoc, Database acCurDb, Editor ed, ConstrElement constrElement)
        {
            // Исходные данные для таблицы
            armtypeList = Functions.Functions.GetVrsColumn(constrElement);
            constrName = constrElement.ConstrName;
        }

        public void PrintData(Editor ed)
        {
            ed.WriteMessage($"\n{constrName}\n");
            foreach (var kvp in this.armtypeList)
            {

                ed.WriteMessage($"\nМарка {kvp.Key.Diametr}  {kvp.Key.Klass}    Масса  {kvp.Value}  ");
            }
            ed.WriteMessage($"\n");
        }
    }
}





