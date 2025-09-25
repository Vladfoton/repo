using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using Select_obj;
using System.Collections.Generic;





namespace Select_Parameters
{
    public class SelParameters
    ///
    // Командный класс выбора в autocade блоков "parameters" и
    // чтение и обработка данных в них вызов команды в 
    // командной строке autocad: "SelParameters"
    ///

    {
        [CommandMethod("SelParameters")]
        public void ComandSelParameters()
        {
            Document acDoc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            if (acDoc == null)
                return;
            Database acCurDb = acDoc.Database;
            Editor ed = acDoc.Editor;
            List<Property> parametersList = new List<Property>();



            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                //PromptSelectionResult acSSPrompt = acDoc.Editor.GetSelection();
                List<ObjectId> objectIdList = Functions.Functions.SelectByCross(acTrans, acDoc, acCurDb, ed, "INSERT,MULTILEADER", "parameters");//выбор объектов
                ed.WriteMessage($"\nLenList : {objectIdList.Count}");
                foreach (ObjectId acSSObjId in objectIdList)
                {
                    if(acSSObjId == null) continue;
                    if(acSSObjId.ObjectClass.Name == "AcDbBlockReference")
                    { 
                        BlockReference blockRef = acTrans.GetObject(acSSObjId, OpenMode.ForRead) as BlockReference;

                        ed.WriteMessage($"\nType : {blockRef.GetType()}");
                        foreach (ObjectId attRefId in blockRef.AttributeCollection)  // Перебор атрибутов блока
                        {

                            AttributeReference attRef = acTrans.GetObject(attRefId, OpenMode.ForRead) as AttributeReference;
                            if (attRef != null)
                            {
                                //Messages.Message.MessageBoxNoExit($"В блоке parameters неверно задан атрибут {attRef.Tag}. \n Откорректируйте данные и перезапустите программу", "Атрибуты блока заданы неверно!"); //Test message
                                ed.WriteMessage($"\n{attRef.Tag} : {attRef.TextString}");
                            }
                        }
                        ed.WriteMessage($"\nblockRef.Bounds : {blockRef.Bounds.ToString()}");
                        Point3d point3D_Min = blockRef.Bounds.Value.MinPoint;
                        Point3d point3D_Max = blockRef.Bounds.Value.MaxPoint;

                        ed.WriteMessage($"\nblockRef.Bounds.Value.MinPoint : {point3D_Min}"); // координаты левого нижнего и правого верхнего углов прямоугольника выбора
                        ed.WriteMessage($"\nblockRef.Bounds.Value.MaxPoint : {point3D_Max}");
                        // Выполняем выбор объектов в прямоугольнике
                        PromptSelectionResult selectionResult = acDoc.Editor.SelectCrossingWindow(point3D_Min, point3D_Max, null); // null - означает без фильтрации

                        List<int> selectedIdObjectList = new List<int>();

                        if (selectionResult.Status == PromptStatus.OK)
                        {
                            SelectionSet selectionSet = selectionResult.Value;

                            foreach (SelectedObject obj in selectionSet)
                            {


                                ed.WriteMessage($"\nObjectClass.Name: {obj.ObjectId.ObjectClass.Name}");


                            }
                        }
                        else
                        {
                            // Обработка ошибок, если выбор не удался
                        }
                        }


                }
                acTrans.Commit();

            }

        }

        // }


    }
}



