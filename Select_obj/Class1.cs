using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using System;


namespace Select_obj
{
    public class SelObj

    {
        [CommandMethod("SelObj")]
        public void ComandSelObj()
        {
            Document acDoc = Application.DocumentManager.MdiActiveDocument;
            if (acDoc == null) 
                return;
            Database acCurDb = acDoc.Database;
            string str_data;
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                
                PromptSelectionResult acSSPrompt = acDoc.Editor.GetSelection();

                
                if (acSSPrompt.Status == PromptStatus.OK)
                {
                    SelectionSet acSSet = acSSPrompt.Value;

                    Editor ed = acDoc.Editor;
                    
                    foreach (SelectedObject acSSObj in acSSet)

                    {
                        str_data = String.Empty;


                        if (acSSObj != null)
                        {
                            
                            if (acSSObj.ObjectId.ObjectClass.Name == "AcDbBlockReference")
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
                                    if (btr != null && btr.Name == "Мультивыноска v1.1")
                                    {
                                        
                                        foreach (ObjectId attRefId in blockRef.AttributeCollection)
                                        {
                                            AttributeReference attRef = acTrans.GetObject(attRefId, OpenMode.ForRead) as AttributeReference;
                                            if (attRef != null)
                                            {
                                                if (attRef.TextString != "")
                                                {
                                                    if (str_data == "")
                                                        str_data = attRef.TextString;
                                                    else
                                                        str_data += $"\\P{attRef.TextString}";
                                                }

                                            }
                                        }

                                        
                                    }
                                }

                            }
                            else if (acSSObj.ObjectId.ObjectClass.Name == "AcDbMLeader")

                            {
                                MLeader ml = acTrans.GetObject(acSSObj.ObjectId, OpenMode.ForRead) as MLeader;
                                if (ml != null)
                                {
                                    str_data = ml.MText.Text.Replace("\r\n","\\P");

                                }


                            }

                        }
                        if (str_data != "")
                        {
                            ed.WriteMessage("\nLeader text :" + str_data);
                        }
                    }



                    acTrans.Commit();

                }


                
            }


        }


    }
}
