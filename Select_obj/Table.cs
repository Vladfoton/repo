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
            //Исходные данные для таблицы
            int numCol = 6;
            int numRow = 10;
            string tablestyleName = "Спецификация КЖ";
            // Установка ширины столбцов и высоты строк
            int[] columnWidthList = new int[] { 15, 60, 65, 10, 15, 20 };
            int[] rowHeigthList = new int[] { 16, 16, 8 };
            string tableTitle = "Спецификация";
            string[] tableHeader = {"Поз.", "Обозначение", "Наименование", "Кол.", "Масса ед.,кг", "Приме- чание"};

            // Создание таблицы
            Table newTable = new Table();

            //Настройка границ


            newTable.HorizontalCellMargin (0, 0).Weight = LineWeight.LineWeight025;

            Cell cell = newTable.Cells[0,0];
            Cell cell1 = newTable.GetCell(1, 1);
            newTable.Cells.  LineWeight.LineWeight025;

            // Настройка стиля таблицы
            ObjectId tableStyleDictId = acCurDb.TableStyleDictionaryId;
            DBDictionary tableStyleDict = acTrans.GetObject(tableStyleDictId, OpenMode.ForRead) as DBDictionary;
            ObjectId tableStyleId = ObjectId.Null;
            tableStyleId = tableStyleDict.GetAt(tablestyleName);
            newTable.TableStyle = tableStyleId;

            // Установка размера таблицы
            newTable.SetSize(numRow, numCol); 

            for (int i = 0; i < columnWidthList.Length; i++)
            {
                newTable.Columns[i].Width = columnWidthList[i];
            }
            for (int i = 0; i < newTable.Rows.Count; i++)
            {
                if (i < rowHeigthList.Length-1)
                {
                    newTable.Rows[i].Height = rowHeigthList[i];
                }
                else
                {
                    newTable.Rows[i].Height = rowHeigthList[rowHeigthList.Length-1];
                }
            }
            // Заполнение заголовка и шапки
            newTable.Cells[0,0].TextString = tableTitle;
            for (int i = 0; i < tableHeader.Length; i++)
            {
                newTable.Cells[1, i].TextString = tableHeader[i];
            }

            // Точка вставки вводится пеользователем
            PromptPointResult ppr = ed.GetPoint("\nУкажите точку вставки:");
            if (ppr.Status != PromptStatus.OK)
                return;
            Point3d insertionPoint = ppr.Value;
            newTable.Position = insertionPoint;

            // Добавление таблицы в чертеж
            BlockTableRecord bt = (BlockTableRecord)acTrans.GetObject(acDoc.Database.CurrentSpaceId, OpenMode.ForWrite);
            bt.AppendEntity(newTable);
            acTrans.AddNewlyCreatedDBObject(newTable, true);

        }
    }
}
