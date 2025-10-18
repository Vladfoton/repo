using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Select_obj
{
    public class TableSingleConstr
    {

        public TableSingleConstr(Transaction acTrans, Document acDoc, Database acCurDb, Editor ed) 
        {
            // Создание таблицы
            Table newTable = new Table();
            ObjectId tableStyleDictId = acCurDb.TableStyleDictionaryId;
            DBDictionary tableStyleDict = acTrans.GetObject(tableStyleDictId, OpenMode.ForRead) as DBDictionary;
            ObjectId tableStyleId = ObjectId.Null;
            tableStyleId = tableStyleDict.GetAt("Спецификация КЖ");


            newTable.TableStyle = tableStyleId;
            newTable.SetSize(5, 4); // 5 столбцов, 4 строки
            ObjectId myStyle = acCurDb.Tablestyle;









            if (tableStyleDict != null)
            {
                // Create a list to hold the names
                List<string> tableStyleNames = new List<string>();

                // Iterate through the dictionary entries
                foreach (DBDictionaryEntry entry in tableStyleDict)
                {
                    // The entry key is the name of the table style
                    tableStyleNames.Add(entry.Key);
                }

                // Print the list of table style names to the command line
                acDoc.Editor.WriteMessage("\n--- Found {0} Table Styles ---", tableStyleNames.Count);
                foreach (string styleName in tableStyleNames)
                {
                    acDoc.Editor.WriteMessage("\n  - {0}", styleName);
                }
            }
            else
            {
                acDoc.Editor.WriteMessage("\nError: Could not access the TableStyleDictionary.");
            }


            Point3d insertPoint = new Point3d(10, 10, 0);
            newTable.Position = insertPoint;

            // Установка текста в ячейки (пример)
            newTable.Cells[2, 2].TextString = "Заголовок 1";
            newTable.Cells[3, 3].TextString = "Значение 1";

            // Добавление таблицы в чертеж
            BlockTableRecord bt = (BlockTableRecord)acTrans.GetObject(acDoc.Database.CurrentSpaceId, OpenMode.ForWrite);
            bt.AppendEntity(newTable);
            acTrans.AddNewlyCreatedDBObject(newTable, true);

        }
    }
}
