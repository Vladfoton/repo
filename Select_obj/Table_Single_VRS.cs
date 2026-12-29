using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;

namespace Select_obj
{
    public class Table_Single_VRS
    {
        private Dictionary<ArmType, float> armtypeList;
        private string constrName;

        public Table_Single_VRS(Transaction acTrans, Document acDoc, Database acCurDb, Editor ed, ConstrElement constrElement)
        {
            // Исходные данные для ВРС
            armtypeList = Functions.Functions.GetVrsColumn(constrElement); // список позиций
            constrName = constrElement.ConstrName;
            LineWeight lineWeigthThick = LineWeight.LineWeight050; // Толщина толстой линии
            LineWeight lineWeigthThin = LineWeight.LineWeight018;// Толщина тонкой линии
            string tablestyleName = "ВРС";
            int firstColumnWidth = 50;
            int nextColumnWidth = 15;
            int rowHight = 8;


            // Создание таблицы
            Table newTable = new Table();

            // Настройка стиля таблицы
            // Настройка стиля таблицы
            ObjectId tableStyleDictId = acCurDb.TableStyleDictionaryId;
            DBDictionary tableStyleDict = acTrans.GetObject(tableStyleDictId, OpenMode.ForRead) as DBDictionary;
            ObjectId tableStyleId = ObjectId.Null;
            tableStyleId = tableStyleDict.GetAt(tablestyleName);
            newTable.TableStyle = tableStyleId;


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





