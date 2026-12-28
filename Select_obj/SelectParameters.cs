using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Select_obj;
using Select_obj.Utils;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;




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
            Dictionary<string, ConstrElement> constrElementsList = new Dictionary<string, ConstrElement>(); // словарь вида <Марка элемента,ConstrElement>



            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                AcadDatabase db = new AcadDatabase(acTrans, acDoc, acCurDb, ed); // База данных

                List<ObjectId> objectIdList = Functions.Functions.SelectBySelFrameAndFilter(acTrans, acDoc, acCurDb, ed, "INSERT", "parameters");//выбор объектов блок с именем "parameters"
                foreach (ObjectId acSSObjId in objectIdList)
                {
                    if (acSSObjId == null)
                    {
                        continue;
                    }
                    else
                    {
                        BlockReference blockRef = acTrans.GetObject(acSSObjId, OpenMode.ForRead) as BlockReference;
                        Property currProp = new Property(blockRef, acTrans, acDoc, acCurDb, db);
                        if (constrElementsList.ContainsKey(currProp.ConstrName))
                        {
                            constrElementsList[currProp.ConstrName].AddPropertyElement(currProp);
                        }
                        else
                        {
                            constrElementsList.Add(currProp.ConstrName, new ConstrElement(currProp));
                        }

                    }

                }



                //TEST Печать данных
                foreach (ConstrElement constrElem in constrElementsList.Values)
                {
                        constrElem.PrintData(ed);
                }

                //TEST Формирование спецификации


                foreach (ConstrElement constrElem in constrElementsList.Values.OrderBy(n=>n.ConstrName))
                {
                    if (constrElem.SpecificationType)
                    {
                        // Групповая спецификация
                        //TODO Сделать групповую спецификацию
                    }
                    else
                    {
                        TableSingleConstr table = new TableSingleConstr(acTrans, acDoc, acCurDb, ed, constrElem);// Одиночная спецификация
                    }
                }

                //TEST Формирование VRS
                foreach (ConstrElement constrElem in constrElementsList.Values.OrderBy(n => n.ConstrName))
                {
                    if (constrElem.VrsType)
                    {
                        // Групповая ВРС
                        //TODO Сделать групповую ВРС
                    }
                    else
                    {
                        Table_Single_VRS tableVRS = new Table_Single_VRS(acTrans, acDoc, acCurDb, ed, constrElem); //Одиночная ВРС

                        tableVRS.PrintData(ed);
                    }
                }


                //db.PrintData(ed); // Тестовая печать данных базы данных


                acTrans.Commit();
            }



        }




    }

}





