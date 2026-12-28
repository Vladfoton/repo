using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.GraphicsInterface;
using Autodesk.AutoCAD.Runtime;
using Select_obj;
using Select_obj.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Functions
{
    public class Functions
    {
        public static bool IsBlockName(SelectedObject acSSObj, string blockName, Transaction acTrans)
        ///
        /// функция проверяет имя блока выбранного объекта acSSObj и возвращает true если объект является блоком и его имя 
        /// совпадает с blockName
        /// 
        {
            if (acSSObj == null) return false;
            if (acSSObj.ObjectId.ObjectClass.Name == "AcDbBlockReference")// Если объект в выборке является блоком
            {
                BlockReference blockRef = acTrans.GetObject(acSSObj.ObjectId, OpenMode.ForRead) as BlockReference;
                {
                    if (blockRef != null)
                    {

                        BlockTableRecord btr;
                        if (blockRef.IsDynamicBlock)
                        {
                            btr = (BlockTableRecord)acTrans.GetObject(blockRef.DynamicBlockTableRecord, OpenMode.ForRead);
                        }
                        else
                        {
                            btr = (BlockTableRecord)acTrans.GetObject(blockRef.BlockTableRecord, OpenMode.ForRead);

                        }
                        if (btr != null && btr.Name == blockName) // Если имя блока blockName
                        {
                            return true;

                        }

                    }
                }
            }
            return false;
        }

        public static bool IsBlockNameById(ObjectId objId, string blockName, Transaction acTrans)
        ///
        /// функция проверяет имя блока выбранного объекта gj ID и возвращает true если объект является блоком и его имя 
        /// совпадает с blockName
        /// 
        {
            if (objId.ObjectClass.Name == "AcDbBlockReference")// Если объект в выборке является блоком
            {
                BlockReference blockRef = acTrans.GetObject(objId, OpenMode.ForRead) as BlockReference;
                {
                    if (blockRef != null)
                    {

                        BlockTableRecord btr;
                        if (blockRef.IsDynamicBlock)
                        {
                            btr = (BlockTableRecord)acTrans.GetObject(blockRef.DynamicBlockTableRecord, OpenMode.ForRead);
                        }
                        else
                        {
                            btr = (BlockTableRecord)acTrans.GetObject(blockRef.BlockTableRecord, OpenMode.ForRead);

                        }
                        if (btr != null && btr.Name == blockName) // Если имя блока blockName
                        {
                            return true;

                        }

                    }
                }
            }
            return false;
        }


        #region SelectFunctions
        public static Dictionary<string, string> SelectDataBlocks(Transaction acTrans, Document doc, Database db, Editor ed, string blockName)
        /// summary
        /// функция находит в пространстве модели первый попавшийся BlockReference  с именем blockName 
        ///  и возвращает словарь имен и значений атрибутов этого блока.
        ///  summary
        {
            // Получаем блоки из текущего пространства листа (Model Space)
            BlockTableRecord ms = (BlockTableRecord)acTrans.GetObject(db.CurrentSpaceId, OpenMode.ForRead);

            foreach (ObjectId objId in ms)

            {
                List<string> result = new List<string>();
                // Открываем объект для чтения
                using (Entity obj = (Entity)acTrans.GetObject(objId, OpenMode.ForRead))
                {
                    // Проверяем тип объекта
                    if (IsBlockNameById(objId, blockName, acTrans))
                    {

                        BlockReference blockRef = acTrans.GetObject(objId, OpenMode.ForRead) as BlockReference;
                        if (blockRef != null)
                        {
                            Dictionary<string, string> atrDicts = ReadBlockAtr(acTrans, blockRef);

                            if (atrDicts != null)
                            {
                                return atrDicts;
                            }
                        }
                    }
                }
            }
            return null;
        }

        public static List<BlockReference> SelectDataBlocksByName(Transaction acTrans, Document doc, Database db, Editor ed, string blockName)
        /// summary
        /// функция находит в пространстве модели все блоки BlockReference  с именем blockName 
        ///  и возвращает список блоков.
        ///  summary
        {
            // Получаем блоки из текущего пространства листа (Model Space)
            BlockTableRecord ms = (BlockTableRecord)acTrans.GetObject(db.CurrentSpaceId, OpenMode.ForRead);
            List<BlockReference> rezult = new List<BlockReference>();
            foreach (ObjectId objId in ms)

            {
                //List<BlockReference> result = new List<BlockReference>();
                // Открываем объект для чтения
                using (Entity obj = (Entity)acTrans.GetObject(objId, OpenMode.ForRead))
                {
                    // Проверяем тип объекта
                    if (IsBlockNameById(objId, blockName, acTrans))
                    {

                        BlockReference blockRef = acTrans.GetObject(objId, OpenMode.ForRead) as BlockReference;
                        if (blockRef != null)
                        {
                            rezult.Add(blockRef);

                        }
                    }
                }
            }
            if (rezult != null && rezult.Count > 0)
            {
                return rezult;
            }
            else
            {
                return null;
            }
        }


        public static List<ObjectId> SelectBySelFrameAndFilter(Transaction acTrans, Document doc, Database db, Editor ed, string typeObjects, string blockName)
        /// 
        /// Функция выбора пользователем объектов рамкой выбора с фильтрацией если typeObjects= "INSERT,MULTILEADER" - блоки+ выноски
        /// typeObjects="INSERT" -  только блоки при этом для блоков происходит дополнительная фильтрация по имени блока blockName
        /// возвращает список Id выбраных и отфильтрованных объектов
        /// 
        {

            SelectionFilter filter = new SelectionFilter(new TypedValue[] { new TypedValue(0, typeObjects) });

            // Создаем новый набор выделенных объектов
            PromptSelectionResult psr = ed.GetSelection(filter);
            List<ObjectId> objectIdList = new List<ObjectId>();
            if (psr.Status == PromptStatus.OK)
            {
                SelectionSet ss1 = psr.Value; // Получаем набор выбранных объектов
                foreach (SelectedObject acSSObj in ss1)
                {
                    if (acSSObj != null) // если в выборке что то есть
                    {
                        if (Functions.IsBlockName(acSSObj, blockName, acTrans)) // Если это блок и имя блока blockName
                        {
                            objectIdList.Add(acSSObj.ObjectId);
                        }
                        else if (typeObjects == "INSERT,MULTILEADER" && acSSObj.ObjectId.ObjectClass.Name == "AcDbMLeader") // Если требуется выбрать выноски и объект является выноской
                        {
                            objectIdList.Add(acSSObj.ObjectId);
                        }
                    }
                }
            }
            else
            {
                ed.WriteMessage("\nВыбор не удался.");
            }

            return objectIdList;
        }

        public static List<string> SelectByCoordAndFilter(Transaction acTrans, Document doc, Database db, BlockReference blockRef, string typeObjects, string blockName)
        /// 
        /// Функция выбора пользователем объектов рамкой выбора по координатам блока "property" с фильтрацией если typeObjects= "INSERT,MULTILEADER" - блоки+ выноски
        /// typeObjects="INSERT" -  только блоки при этом для блоков происходит дополнительная фильтрация по имени блока blockName
        /// возвращает список список текста в атрибутах и в выносках выбраных и отфильтрованных объектов
        /// 
        {
            List<string> pozitions = new List<string>();
            SelectionFilter filter = new SelectionFilter(new TypedValue[] { new TypedValue(0, typeObjects) });
            PromptSelectionResult psr = doc.Editor.SelectCrossingWindow(blockRef.Bounds.Value.MinPoint, blockRef.Bounds.Value.MaxPoint, filter); // null - означает без фильтрации
                                                                                                                                                 // Создаем новый набор выделенных объектов

            if (psr.Status == PromptStatus.OK)
            {
                SelectionSet ss1 = psr.Value; // Получаем набор выбранных объектов
                foreach (SelectedObject acSSObj in ss1)
                {
                    if (acSSObj != null) // если в выборке что то есть
                    {
                        string strAtribut = ""; // Строка атрибута в блоке
                        if (Functions.IsBlockName(acSSObj, blockName, acTrans)) // Если это блок и имя блока blockName
                        {
                            BlockReference blockLeader = acTrans.GetObject(acSSObj.ObjectId, OpenMode.ForRead) as BlockReference;

                            foreach (ObjectId attRefId in blockLeader.AttributeCollection)
                            {
                                AttributeReference attRef = acTrans.GetObject(attRefId, OpenMode.ForRead) as AttributeReference;
                                if (attRef != null)
                                {
                                    if (attRef.TextString != "")
                                    {
                                        if (strAtribut == "")
                                            strAtribut = attRef.TextString;
                                        else
                                            strAtribut += $"\\P{attRef.TextString}";
                                    }

                                }
                            }

                        }
                        else if (typeObjects == "INSERT,MULTILEADER" && acSSObj.ObjectId.ObjectClass.Name == "AcDbMLeader") // Если требуется выбрать выноски и объект является выноской
                        {
                            MLeader ml = acTrans.GetObject(acSSObj.ObjectId, OpenMode.ForRead) as MLeader;
                            if (ml != null)
                            {
                                strAtribut = ml.MText.Text.Replace("\r\n", "\\P");

                            }
                        }

                        if (strAtribut != "")
                        {
                            pozitions.Add(strAtribut.Trim().Replace(" ", ""));
                        }
                    }
                }
            }

            return pozitions;
        }

        public static List<BlockReference> SelectAllBlocks(Transaction acTrans, Document doc, Database db, Editor ed)
        ///
        /// функция выбирает все объекты BlockReference в пространстве модели и возвращает список этих объектов
        ///  
        {
            // Создаем коллекцию для хранения найденных блоков
            List<BlockReference> blockReferences = new List<BlockReference>();

            {
                // Получаем блоки из текущего пространства листа (Model Space)
                // Если нужно искать в другом пространстве, используйте другую переменную (например, PaperSpace)
                BlockTableRecord ms = (BlockTableRecord)acTrans.GetObject(db.CurrentSpaceId, OpenMode.ForRead);

                foreach (ObjectId objId in ms)
                {
                    // Открываем объект для чтения
                    using (Entity obj = (Entity)acTrans.GetObject(objId, OpenMode.ForRead))
                    {
                        // Проверяем тип объекта
                        if (obj is BlockReference blockRef)
                        {
                            blockReferences.Add(blockRef);
                        }
                    }
                    ed.WriteMessage($"\nLen {blockReferences.Count}   Block  {blockReferences[0].Name}");
                }

            }
            return blockReferences;

        }

        #endregion SelectFunctions

        public static Dictionary<string, string> ReadBlockAtr(Transaction acTrans, BlockReference blockRef)
        /// Функция Считывает атрибуты блоков  и возвращает словарь атрибутов вида Tag:Value
        {
            Dictionary<string, string> rezult = new Dictionary<string, string>();


            foreach (ObjectId attRefId in blockRef.AttributeCollection)  // Перебор атрибутов блока
            {
                AttributeReference attRef = acTrans.GetObject(attRefId, OpenMode.ForRead) as AttributeReference;
                if (attRef != null)
                {
                    rezult.Add(attRef.Tag, attRef.TextString);
                }
            }
            if (rezult != null && rezult.Count > 0)
                return rezult;
            return null;
        }


        public static Dictionary<string, List<string>> SelectAllBlocksByPattern(Transaction acTrans, Document doc, Database db, Editor ed, string pattern)

        {
            //
            // Функция выбирает все блоки с именем соответствующему шаблону и возвращает словарь вида <Имя блока: Атрибут[]>
            // 
            Dictionary<string, List<string>> rezult = new Dictionary<string, List<string>>();

            BlockTable acBlkTbl = acTrans.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;

            // Получите блок по имени (замените "ВашеИмяБлока" на реальное имя)
            //string pattern = "^[ПГХРXP]?\\d{1,2}[гвВГ]?-\\d*";
            //if (acBlkTbl.Has(blockName))
            //{
            //ObjectId blockId = acBlkTbl[blockName];

            BlockTableRecord space = (BlockTableRecord)acTrans.GetObject(db.CurrentSpaceId, OpenMode.ForRead);
            // Найдите ссылки на этот блок в пространстве модели
            //BlockTableSpace space = acTrans.GetObject(db.CurrentSpaceId, OpenMode.ForRead) as BlockTableSpace;
            foreach (ObjectId objId in space)
            {
                using (Entity obj = (Entity)acTrans.GetObject(objId, OpenMode.ForRead))
                    if (obj is BlockReference blockRef && Regex.IsMatch(blockRef.Name, pattern))
                    {
                        // Проверьте, есть ли у блока атрибуты
                        if (blockRef.AttributeCollection != null && blockRef.AttributeCollection.Count > 0)
                        {
                            //System.Windows.Forms.MessageBox.Show($"Атрибуты для блока '{blockRef.Name}' (ID: {blockRef.Id.Handle.ToString()}):");

                            // Итерируйте по атрибутам блока
                            foreach (ObjectId attrId in blockRef.AttributeCollection)
                            {
                                AttributeReference attribute = acTrans.GetObject(attrId, OpenMode.ForRead) as AttributeReference;
                                if (attribute != null && attribute.TextString != null && attribute.TextString != "")
                                {

                                    if (rezult.ContainsKey(blockRef.Name.Replace("-0", "-")))// Преобразование  марки  из П10-01 в П10-1
                                    {
                                        rezult[blockRef.Name.Replace("-0", "-")].Add(attribute.TextString);
                                    }
                                    else
                                    {
                                        rezult[blockRef.Name.Replace("-0", "-")] = new List<string>() { attribute.TextString };
                                    }

                                }
                            }
                        }
                        else
                        {
                            System.Windows.Forms.MessageBox.Show($"У блока '{blockRef.Name}' (ID: {blockRef.Id.Handle.ToString()}) нет атрибутов.");
                        }
                    }
            }
            return rezult;




        }
        public static string RoundDigit(float num)
        {
            string rezult = string.Empty;
            if (num > 9999.999)
            {
                rezult = (Convert.ToString(Math.Round(num, 0)).Replace(".", ",")); // округляем до целого числа
            }
            else if (num > 999.999)
            {
                rezult = Convert.ToString(Math.Round(num, 1)).Replace(".", ","); // округляем до 1 знака после запятой
            }
            else if (num > 99.999)
            {
                rezult = Convert.ToString(Math.Round(num, 2)).Replace(".", ","); // округляем до 2 знаков после запятой
            }
            else
            {
                rezult = Convert.ToString(Math.Round(num, 3)).Replace(".", ","); // округляем до 3 знаков после запятой
            }
            if (num <= 9999.999 && !rezult.Contains(',')) //Если после округления получилось целое число то добавить ",0"
            {
                rezult += ",0";
            }
            return rezult;
        }



        public static uint ArmGetGradeLevel(string marka, byte diametr, bool isMetrPogon, char[] armGradeLevel)
        {   // Функция формирует число для сортировки арматурных позиций в спецификации.
            //  a.b.c.dd.eeeee
            // a - Форма стержня (Индекс в массиве armGradeLevel)
            // b - 1 если штучная, 0 - м.п.
            // c - Индекс класса арматуры 0 - А500,  1 - А240, 2- Вр1 
            // dd - диаметр
            // eeeee - Индекс или длинна штучной позиции
            uint gradeLevel = 0;
            gradeLevel += !isMetrPogon ? 100000000u : 0u;            // b - 1 если штучная, 0 - м.п.
            //gradeLevel += !Char.IsLetter(marka, 0) ? 10000000u : 0u;
            gradeLevel += diametr * 100000u; // dd - диаметр

            for (uint i = 0; i < armGradeLevel.Length; i++)
            {
                if (marka[0] == armGradeLevel[i])
                {
                    gradeLevel += i * 1000000000u;// a - Форма стержня (Индекс в массиве armGradeLevel)
                    break;
                }
            }
            if (marka.Contains('-'))
            {
                int dashIndex = marka.IndexOf('-');
                gradeLevel += uint.Parse(marka.Substring(dashIndex + 1));// eeeee - Индекс или длинна штучной позиции
            }

            if (marka.Contains('г'))
            {
                gradeLevel += 10000000;// c - Индекс класса арматуры 0 - А500,  1 - А240, 2- Вр1 
            }
            if (marka.Contains('в'))
            {
                gradeLevel += 20000000;// c - Индекс класса арматуры 0 - А500,  1 - А240, 2- Вр1 
            }

            return gradeLevel;
        }

        public static uint KarkasGetGradeLevel(string marka, string[] konstrGradeLevel)
        {   // Функция формирует число для сортировки арматурных позиций в спецификации.
            //  aa.bb.cc
            // aa - Вид каркаса (Индекс в массиве konstrGradeLevel)
            // bbbb - Индекс в марке после .
            // cссс - Индекс в марке после -

            uint gradeLevel = 0;

            for (uint i = 0; i < konstrGradeLevel.Length; i++)
            {
                if (marka.Contains(konstrGradeLevel[i]))
                {
                    gradeLevel += i * 1000000u;// a - Форма стержня (Индекс в массиве armGradeLevel)
                    break;
                }
            }

            string result = new string(marka.Where(t => char.IsDigit(t)).ToArray());
            gradeLevel += uint.Parse(result) * 10000u;

            if (marka.Contains('-'))
            {
                int dashIndex = marka.IndexOf('-');
                gradeLevel += uint.Parse(marka.Substring(dashIndex + 1));//  - Индекс
            }

            if (marka.Contains('.'))
            {
                int dashIndex = marka.IndexOf('.');
                gradeLevel += 100u * uint.Parse(marka.Substring(dashIndex + 1));//  - Индекс
            }
            if (gradeLevel < 100000u) gradeLevel += 100000000u;
            return gradeLevel;

        }

        


        public static int GetSpecRowCount(ConstrElement constrElement)
        {
            int rowCount = 0;
            // Функция определяет необходимую высоту спецификации для арматурнях позиций
            // TODO Добавить с учетом каркасов, закладных и материалов
            foreach (Property property in constrElement.PropertyList.Values)
            {
                if(property.ArmPozitionsList.Count>0)
                    rowCount += property.ArmPozitionsList.Count+1;
                if (property.KarkasList.Count > 0)
                    rowCount += property.KarkasList.Count+1;
            }

            if (constrElement.PropertyList.Count == 1)
            {
                return rowCount + 5;
            }
            else
            {
                return rowCount + 5 + constrElement.PropertyList.Count;
            }

        }


        public static Dictionary<ArmType, float> GetVrsColumnCount(ConstrElement constrElement)
        {
            // Функция создает словарь <Тип арматуры, общая масса этого типа в рамках конструктивного элемента без учета закладных деталей>
            var rezult = new Dictionary<ArmType, float>();
            foreach (Property property in constrElement.PropertyList.Values)
            { 
                foreach(Armatura arm in property.ArmPozitionsList.Values) // Суммирование арматурных позиций
                {
                    if(rezult.ContainsKey(arm.ArmType))
                        {
                            if(arm.IsMetrPogony)
                                rezult[arm.ArmType] += arm.Massa * arm.Length;
                            else rezult[arm.ArmType] += arm.Massa * arm.Count;
                        }
                    else
                    {
                        if (arm.IsMetrPogony)
                            rezult.Add(arm.ArmType, arm.Massa * arm.Length);
                        else rezult.Add(arm.ArmType, arm.Massa * arm.Count);

                    }
                }

                foreach (Karkas kark in property.KarkasList.Values)
                {
                    foreach (Armatura arm in kark.KarkasData.ArmList) // Суммирование арматурных позиций
                    {
                        if (rezult.ContainsKey(arm.ArmType))
                        {
                            if (arm.IsMetrPogony)
                                rezult[arm.ArmType] += arm.Massa * arm.Length/1000;
                            else rezult[arm.ArmType] += arm.Massa * arm.Count;
                        }
                        else
                        {
                            if (arm.IsMetrPogony)
                                rezult.Add(arm.ArmType, arm.Massa * arm.Length/1000);
                            else rezult.Add(arm.ArmType, arm.Massa * arm.Count);

                        }

                    }

                }

            }
            return rezult;



        }

        public static bool KarkasCompareLists(List<Armatura> list1, List<Armatura> list2)
        {
            //Сравнение списков арматуры для сравнения каркасов
            if (list1.Count != list2.Count) return false;
            for (int i = 0; i < list1.Count; i++)
            {
                if (list1[i] != list2[i]) return false;
                if (list1[i].Count != list2[i].Count) return false;
                if (list1[i].Length != list2[i].Length) return false;
            }
            return true;

        }

        public static Dictionary<string, StellPozData>  ConcatSortament(Dictionary<string, StellPozData> dict1, Dictionary<string, StellPozData> dict2)
        {
            // Объединяет два словаря в один с игнорированием повторяющихся ключей (при повтореннии ключей останутся данные из словаря 1
            foreach (var kvp in dict2)
            {
                if (!dict1.ContainsKey(kvp.Key)) // Проверяем на существование ключа
                {
                    dict1.Add(kvp.Key, kvp.Value);
                }

            }
            return dict1;
        }

        public static bool CompareArrays(uint[] arr1, uint[] arr2)
        {
            //Сравнение массивов поэлементно
            if(arr1.Length != arr2.Length) return false;

            for (int i=0 ; i<arr1.Length; i++)
            {
                if(arr1[i] != arr2[i]) return false;
            }
            return true;
        }






    }
}
