using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.DatabaseServices.Filters;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Internal;
using Autodesk.AutoCAD.Runtime;
using Messages;
using Select_obj;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Remoting.Messaging;
using System.Windows.Forms;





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
                PromptSelectionResult acSSPrompt = acDoc.Editor.GetSelection();

                if (acSSPrompt.Status == PromptStatus.OK)
                {
                    SelectionSet acSSet = acSSPrompt.Value;
                    foreach (SelectedObject acSSObj in acSSet)
                    {
                        if (acSSObj != null) // если в выборке что то есть
                        {
                            if (IsBlockName(acTrans, acSSObj, "parameters")) // Если это блок и имя блока "parameters"
                            {
                                BlockReference blockRef = acTrans.GetObject(acSSObj.ObjectId, OpenMode.ForRead) as BlockReference;

                                ed.WriteMessage($"\nType : {blockRef.GetType()}");
                                foreach (ObjectId attRefId in blockRef.AttributeCollection)  // Перебор атрибутов блока
                                {

                                    AttributeReference attRef = acTrans.GetObject(attRefId, OpenMode.ForRead) as AttributeReference;
                                    if (attRef != null)
                                    {

                                        //DialogResult result = MessageBox.Show($"В блоке parameters неверно задан атрибут {attRef.Tag}. \n Откорректируйте данные и перезапустите программу", "Атрибуты блока заданы неверно!", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                        Messages.Message.MessageBoxNoExit($"В блоке parameters неверно задан атрибут {attRef.Tag}. \n Откорректируйте данные и перезапустите программу", "Атрибуты блока заданы неверно!");
                                        //MessageBox.Show($"111_В блоке parameters неверно задан атрибут {attRef.Tag}. \n Откорректируйте данные и перезапустите программу", "Атрибуты блока заданы неверно!", MessageBoxButtons.OK, MessageBoxIcon.Information);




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

                    }

                }
            ExitProgramm:
                acTrans.Commit();

            }





        }








        private bool IsBlockName(Transaction acTrans, SelectedObject acSSObj, string blockName)
        ///
        /// функция проверяет имя блока выбранного объекта ивозвращает true если объект является блоком и его имя 
        /// совпадает с blockName
        /// 
        {
            if (acSSObj.ObjectId.ObjectClass.Name == "AcDbBlockReference")// Если объект в выборке является блоком
            {
                BlockReference blockRef = acTrans.GetObject(acSSObj.ObjectId, OpenMode.ForRead) as BlockReference;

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
            return false;
        }
    }


}

