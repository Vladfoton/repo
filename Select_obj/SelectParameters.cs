using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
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
            List<Property> propertyList = new List<Property>();



            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                //PromptSelectionResult acSSPrompt = acDoc.Editor.GetSelection();
                List<ObjectId> objectIdList = Functions.Functions.SelectBySelFrameAndFilter(acTrans, acDoc, acCurDb, ed, "INSERT", "parameters");//выбор объектов блок с именем "parameters"
                foreach (ObjectId acSSObjId in objectIdList)
                {
                    if (acSSObjId == null) continue;
                    {
                        BlockReference blockRef = acTrans.GetObject(acSSObjId, OpenMode.ForRead) as BlockReference;

                        propertyList.Add(new Property(blockRef, acTrans, acDoc, acCurDb));

                    }
                }
                foreach (Property obj in propertyList)
                {
                    ed.WriteMessage($"\n\nObject: {obj.ConstrName}");

                    foreach (ObjectId objId in obj.listOfLeadersAndBlocks)
                    {
                        ed.WriteMessage($"\nObjectClass.Name: {objId.ObjectClass.Name}");
                    }
                }
             acTrans.Commit();
            }




        }


    }

}





