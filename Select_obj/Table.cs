using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
//using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using System.Collections.Generic;
using System.Linq;

namespace Select_obj
{
    public class TableSingleConstr
    {

        public TableSingleConstr(Transaction acTrans, Document acDoc, Database acCurDb, Editor ed, ConstrElement constrElement)
        {
            //Исходные данные для таблицы
            int numCol = 6;
            int numRow = Functions.Functions.GetSpecRowCount(constrElement);
            string tablestyleName = "Спецификация КЖ";
            int[] columnWidthList = new int[] { 15, 55, 65, 15, 15, 20 };
            int[] rowHeigthList = new int[] { 16, 16, 8 };
            string tableTitle = $"Спецификация {constrElement.ConstrName}";
            string[] tableHeader = { "Поз.", "Обозначение", "Наименование", "Кол.", "Масса ед.,кг", "Приме- чание" };
            LineWeight lineWeigthThick = LineWeight.LineWeight050; // Толщина толстой линии
            LineWeight lineWeigthThin = LineWeight.LineWeight018;// Толщина тонкой линии

            // Создание таблицы
            Table newTable = new Table();


            // Настройка стиля таблицы
            ObjectId tableStyleDictId = acCurDb.TableStyleDictionaryId;
            DBDictionary tableStyleDict = acTrans.GetObject(tableStyleDictId, OpenMode.ForRead) as DBDictionary;
            ObjectId tableStyleId = ObjectId.Null;
            tableStyleId = tableStyleDict.GetAt(tablestyleName);
            newTable.TableStyle = tableStyleId;

            // Установка размера таблицы
            newTable.SetSize(numRow, numCol);
            // Установка ширины столбцов и высоты строк
            for (int i = 0; i < columnWidthList.Length; i++)
            {
                newTable.Columns[i].Width = columnWidthList[i];
            }
            for (int i = 0; i < newTable.Rows.Count; i++)
            {
                if (i < rowHeigthList.Length - 1)
                {
                    newTable.Rows[i].Height = rowHeigthList[i];
                }
                else
                {
                    newTable.Rows[i].Height = rowHeigthList[rowHeigthList.Length - 1];
                }
            }

            //Настройка границ
            //Title
            Cell cell = newTable.Cells[0, 0];
            cell.Borders.Left.IsVisible = false;
            cell.Borders.Top.IsVisible = false;
            cell = newTable.Cells[0, 5];
            cell.Borders.Right.IsVisible = false;
            //data
            for (int col = 0; col < newTable.Columns.Count; col++)
            {
                for (int row = 1; row < newTable.Rows.Count; row++)
                {
                    newTable.Cells[row, col].Borders.Left.LineWeight = lineWeigthThick;
                    newTable.Cells[row, col].Borders.Right.LineWeight = lineWeigthThick;
                    if (row == 1)// Первая строка (Шапка)
                    {
                        newTable.Cells[row, col].Borders.Top.LineWeight = lineWeigthThick;
                        newTable.Cells[row, col].Borders.Bottom.LineWeight = lineWeigthThick;
                    }
                    else if (row == newTable.Rows.Count - 2) // Предпоследняя строка
                    {
                        newTable.Cells[row, col].Borders.Bottom.LineWeight = lineWeigthThick;
                    }
                    else if (row == newTable.Rows.Count - 1) // Последняя строка Ведомость деталей
                    {
                        ;
                        newTable.Cells[row, col].Borders.Left.IsVisible = false;
                        newTable.Cells[row, col].Borders.Bottom.IsVisible = false;
                        newTable.Cells[row, col].Borders.Right.IsVisible = false;
                        newTable.Cells[row, col].Borders.Top.LineWeight = lineWeigthThick;

                    }
                    else // Строки данных
                    {
                        newTable.Cells[row, col].Borders.Bottom.LineWeight = lineWeigthThin;
                    }
                }
            }

            //Объединение ячеек нижней строки (см. вед деталей)

            CellRange range = CellRange.Create(newTable, newTable.Rows.Count - 1, 0, newTable.Rows.Count - 1, newTable.Columns.Count - 1);
            newTable.MergeCells(range);

            // Заполнение заголовка и шапки
            newTable.Cells[0, 0].TextString = tableTitle;
            for (int i = 0; i < tableHeader.Length; i++)
            {
                newTable.Cells[1, i].TextString = tableHeader[i];
            }

            // Заполнение данными
            FillTable(newTable, constrElement, columnWidthList);

            // Точка вставки вводится пеользователем
            PromptPointResult ppr = ed.GetPoint($"\nУкажите точку вставки спецификации {constrElement.ConstrName} :");
            if (ppr.Status != PromptStatus.OK)
                return;
            Point3d insertionPoint = ppr.Value;
            newTable.Position = insertionPoint;

            // Добавление таблицы в чертеж
            BlockTableRecord bt = (BlockTableRecord)acTrans.GetObject(acDoc.Database.CurrentSpaceId, OpenMode.ForWrite);
            bt.AppendEntity(newTable);
            acTrans.AddNewlyCreatedDBObject(newTable, true);

        }

        private void FillTable(Table newTable, ConstrElement constrElement, int[] columnWidthList)
        {
            int row = 2;
            foreach (Property property in constrElement.PropertyList.Values.OrderBy(n=>n.Level))
            {

                if (constrElement.PropertyList.Count > 1)
                {
                    newTable.Cells[row, 2].TextString = @"{\L" + property.Level + @"\l}";
                    newTable.Cells[row, 2].Alignment = CellAlignment.MiddleCenter;
                    row++;
                }
                if (property.KarkasList.Count > 0)
                {
                    newTable.Cells[row, 2].TextString = @"{\L" + "Сборочные единицы" + @"\l}";
                    newTable.Cells[row, 2].Alignment = CellAlignment.MiddleCenter;
                    row++;
                    row = FillTableKarkas(newTable, columnWidthList, row, property);
                }

                if (property.ArmPozitionsList.Count > 0)
                {
                    newTable.Cells[row, 2].TextString = @"{\L" + "Детали" + @"\l}";
                    newTable.Cells[row, 2].Alignment = CellAlignment.MiddleCenter;
                    row++;
                    row = FillTableArm(newTable, columnWidthList, row, property);
                }
            }
        }

        private int FillTableArm(Table newTable, int[] columnWidthList, int row, Property property)
        {
            // Заполнение таблицы арматурными позициями

            List<Armatura> sortedArmValues = new List<Armatura>(property.ArmPozitionsList.Values);
            sortedArmValues.Sort((p1, p2) => p1.armGradeLevel.CompareTo(p2.armGradeLevel));
            foreach (Armatura arm in sortedArmValues)
            {
                if (arm.IsVedomostDetaley) newTable.Cells[newTable.Rows.Count - 1, 0].TextString = " * - см. ведомость деталей";
                if (arm.Marka.Length > 7 && newTable.Columns[0].Width == columnWidthList[0])
                {
                    newTable.Columns[0].Width += 5;// Если Марка больше 7 символов то уширение графы Поз
                    newTable.Columns[2].Width -= 5;// и уменьшение графы наименование на 5мм
                }
                newTable.Cells[row, 0].TextString = arm.Marka + ((arm.IsVedomostDetaley) ? "*" : "");
                newTable.Cells[row, 0].Alignment = CellAlignment.MiddleCenter;
                newTable.Cells[row, 1].TextString = arm.ArmType.Standart;
                newTable.Cells[row, 1].Borders.Left.Margin = 0;

                if (arm.IsMetrPogony)
                {
                    newTable.Cells[row, 2].TextString = $"%%c{arm.ArmType.Diametr} {arm.ArmType.Klass}";
                    newTable.Cells[row, 3].TextString = $"{Functions.Functions.RoundDigit(arm.Length / 1000.0f)}"; // Количество
                    newTable.Cells[row, 3].Alignment = CellAlignment.MiddleCenter;
                    newTable.Cells[row, 4].TextString = $"{Functions.Functions.RoundDigit(arm.ArmType.Massa1m)}";
                    newTable.Cells[row, 4].Alignment = CellAlignment.MiddleCenter;
                    newTable.Cells[row, 5].TextString = $"п.м.";
                    newTable.Cells[row, 5].Alignment = CellAlignment.MiddleCenter;
                }
                else
                {
                    newTable.Cells[row, 2].TextString = $"%%c{arm.ArmType.Diametr} {arm.ArmType.Klass} L={arm.Length}";
                    newTable.Cells[row, 3].TextString = $"{arm.Count}";// Количество
                    newTable.Cells[row, 3].Alignment = CellAlignment.MiddleCenter;
                    newTable.Cells[row, 4].TextString = $"{Functions.Functions.RoundDigit(arm.Massa)}";
                    newTable.Cells[row, 4].Alignment = CellAlignment.MiddleCenter;

                }
                row++;
            }
            //row++;  // можно включить что бы между разделами была пустая строка

            return row;


        }

        private int FillTableKarkas(Table newTable, int[] columnWidthList, int row, Property property)
        {
            // Заполнение таблицы арматурными позициями

            List<Karkas> sortedKarkasValues = new List<Karkas>(property.KarkasList.Values);
            sortedKarkasValues.Sort((p1, p2) => p1.karkasGradeLevel.CompareTo(p2.karkasGradeLevel));
            foreach (Karkas karkas in sortedKarkasValues)
            {
                if (karkas.Marka.Length > 7 && newTable.Columns[0].Width == columnWidthList[0])
                {
                    newTable.Columns[0].Width += 5;// Если Марка больше 7 символов то уширение графы Поз
                    newTable.Columns[2].Width -= 5;// и уменьшение графы наименование на 5мм
                }
                newTable.Cells[row, 0].TextString = karkas.Marka;
                newTable.Cells[row, 0].Alignment = CellAlignment.MiddleCenter;
                newTable.Cells[row, 1].TextString = karkas.KarkasData.Oboznachenie;
                newTable.Cells[row, 1].Borders.Left.Margin = 0;
                newTable.Cells[row, 2].TextString = karkas.KarkasData.Naimenovanie;
                if (karkas.IsMetrPogon)
                {

                    newTable.Cells[row, 3].TextString = $"{Functions.Functions.RoundDigit(karkas.Length / 1000.0f)}"; // Количество
                    newTable.Cells[row, 3].Alignment = CellAlignment.MiddleCenter;
                    newTable.Cells[row, 4].TextString = $"{Functions.Functions.RoundDigit(karkas.Massa)}";
                    newTable.Cells[row, 4].Alignment = CellAlignment.MiddleCenter;
                    newTable.Cells[row, 5].TextString = $"п.м.";
                    newTable.Cells[row, 5].Alignment = CellAlignment.MiddleCenter;
                }
                else
                {
                    newTable.Cells[row, 3].TextString = $"{karkas.Count}";// Количество
                    newTable.Cells[row, 3].Alignment = CellAlignment.MiddleCenter;
                    newTable.Cells[row, 4].TextString = $"{Functions.Functions.RoundDigit(karkas.Massa)}";
                    newTable.Cells[row, 4].Alignment = CellAlignment.MiddleCenter;
                }
                row++;
            }
            //row++;  // можно включить что бы между разделами была пустая строка

            return row;


        }
    }
}
