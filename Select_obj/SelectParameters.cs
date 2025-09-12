using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;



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
            Document acDoc = Application.DocumentManager.MdiActiveDocument;
            if (acDoc == null)
                return;
            Database acCurDb = acDoc.Database;
            Editor ed = acDoc.Editor;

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
                                    if (btr != null && btr.Name == "parameters") // Если имя блока "parameters"
                                    {

                                        foreach (ObjectId attRefId in blockRef.AttributeCollection)  // Перебор атрибутов блока
                                        {
                                            AttributeReference attRef = acTrans.GetObject(attRefId, OpenMode.ForRead) as AttributeReference;
                                            if (attRef != null)
                                            {
                                                ed.WriteMessage($"\n{attRef.Tag} : {attRef.TextString}");

                                                

                                            }
                                        }
                                        ed.WriteMessage($"\nblockRef.Bounds : {blockRef.Bounds.ToString()}");
                                        ed.WriteMessage($"\nblockRef.Bounds.Value.MinPoint : {blockRef.Bounds.Value.MinPoint}");
                                        ed.WriteMessage($"\nblockRef.Bounds.Value.MaxPoint : {blockRef.Bounds.Value.MaxPoint}");


                                    }

                                }

                            }

                        }


                    }



                    acTrans.Commit();

                }



            }


        }


    }
}

