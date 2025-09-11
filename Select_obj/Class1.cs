using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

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
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                
                PromptSelectionResult acSSPrompt = acDoc.Editor.GetSelection();

                
                if (acSSPrompt.Status == PromptStatus.OK)
                {
                    SelectionSet acSSet = acSSPrompt.Value;

                    Editor ed = acDoc.Editor;
                    
                    foreach (SelectedObject acSSObj in acSSet)
                    {
                        
                        if (acSSObj != null)
                        {
                            
                            if (acSSObj.ObjectId.ObjectClass.Name == "AcDbBlockReference")
                            {
                                BlockReference blockRef = acTrans.GetObject(acSSObj.ObjectId, OpenMode.ForRead) as BlockReference;
                                BlockTableRecord btr;
                                if (blockRef.IsDynamicBlock)
                                {
                                    btr = (BlockTableRecord)acTrans.GetObject(blockRef.DynamicBlockTableRecord, OpenMode.ForRead);
                                }
                                else
                                {
                                    btr = (BlockTableRecord)acTrans.GetObject(blockRef.BlockTableRecord, OpenMode.ForRead);

                                }
                                if (btr != null)
                                {
                                    ed.WriteMessage("blockRef.Name :" + btr.Name);
                                }


                                if (blockRef != null)
                                {
                                    ed.WriteMessage($"\nAttributes for Block: {blockRef.Name}");

                                    foreach (ObjectId attRefId in blockRef.AttributeCollection)
                                    {
                                        AttributeReference attRef = acTrans.GetObject(attRefId, OpenMode.ForRead) as AttributeReference;
                                        if (attRef != null)
                                        {
                                            ed.WriteMessage($"\n  Tag: {attRef.Tag}, Value: {attRef.TextString}");

                                        }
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
