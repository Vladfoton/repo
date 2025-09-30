using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using System.Collections.Generic;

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
        /// функция проверяет имя блока выбранного объекта acSSObj и возвращает true если объект является блоком и его имя 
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


        public static List<string> SelectDataBlocks(Transaction tx, Document doc, Database db, Editor ed, string blockName)
        ///
        /// функция находит в пространстве модели первый попавшийся BlockReference  с именем blockName 
        ///  и возвращает список атрибутов этого блока.
        ///  
        {


                // Получаем блоки из текущего пространства листа (Model Space)
                // Если нужно искать в другом пространстве, используйте другую переменную (например, PaperSpace)
                BlockTableRecord ms = (BlockTableRecord)tx.GetObject(db.CurrentSpaceId, OpenMode.ForRead);

                foreach (ObjectId objId in ms)

                {
                    List<string> result = new List<string>();
                    // Открываем объект для чтения
                    using (Entity obj = (Entity)tx.GetObject(objId, OpenMode.ForRead))
                    {
                        // Проверяем тип объекта
                        if (IsBlockNameById(objId, blockName, tx))
                        {

                            BlockReference blockRef1 = tx.GetObject(objId, OpenMode.ForRead) as BlockReference;

                            foreach (ObjectId attRefId in blockRef1.AttributeCollection)  // Перебор атрибутов блока
                            {
                                AttributeReference attRef = tx.GetObject(attRefId, OpenMode.ForRead) as AttributeReference;
                                if (attRef != null)
                                {
                                    result.Add(attRef.TextString);

                                }
                            }

                            if (result.Count > 0)
                            {
                                return result;
                            }

                        }
                    }
                }
                return null;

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

        public static List<ObjectId> SelectByCoordAndFilter(Transaction acTrans, Document doc, Database db, BlockReference blockRef, string typeObjects, string blockName)
        /// 
        /// Функция выбора пользователем объектов рамкой выбора по координатам блока "property" с фильтрацией если typeObjects= "INSERT,MULTILEADER" - блоки+ выноски
        /// typeObjects="INSERT" -  только блоки при этом для блоков происходит дополнительная фильтрация по имени блока blockName
        /// возвращает список Id выбраных и отфильтрованных объектов
        /// 
        {

            SelectionFilter filter = new SelectionFilter(new TypedValue[] { new TypedValue(0, typeObjects) });
            PromptSelectionResult psr = doc.Editor.SelectCrossingWindow(blockRef.Bounds.Value.MinPoint, blockRef.Bounds.Value.MaxPoint, filter); // null - означает без фильтрации
            // Создаем новый набор выделенных объектов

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

            return objectIdList;
        }

        public static List<BlockReference> SelectAllBlocks(Document doc, Database db, Editor ed)
        ///
        /// функция выбирает все объекты BlockReference в пространстве модели и возвращает список этих объектов
        ///  
        {
            // Создаем коллекцию для хранения найденных блоков
            List<BlockReference> blockReferences = new List<BlockReference>();

            using (Transaction tx = db.TransactionManager.StartTransaction())
            {
                // Получаем блоки из текущего пространства листа (Model Space)
                // Если нужно искать в другом пространстве, используйте другую переменную (например, PaperSpace)
                BlockTableRecord ms = (BlockTableRecord)tx.GetObject(db.CurrentSpaceId, OpenMode.ForRead);

                foreach (ObjectId objId in ms)
                {
                    // Открываем объект для чтения
                    using (Entity obj = (Entity)tx.GetObject(objId, OpenMode.ForRead))
                    {
                        // Проверяем тип объекта
                        if (obj is BlockReference blockRef)
                        {
                            blockReferences.Add(blockRef);
                        }
                    }
                    ed.WriteMessage($"\nLen {blockReferences.Count}   Block  {blockReferences[0].Name}");
                }
                //ed.WriteMessage($"\nLen {blockReferences.Count}   Block  {blockReferences[0].Name}");
                tx.Commit(); // Завершаем транзакцию
            }
            return blockReferences;

        }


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
            return rezult;


        }

    }
}
