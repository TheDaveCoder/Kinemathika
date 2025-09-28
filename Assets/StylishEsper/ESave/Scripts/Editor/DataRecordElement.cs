//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using Esper.ESave.Database;
using UnityEngine.UIElements;

namespace Esper.ESave.Editor
{
    public class DataRecordElement : VisualElement
    {
        private SaveState saveState;
        private DataRecord record;
        private Label idLabel;
        private Label dataLabel;

        public DataRecordElement(SaveState saveState, DataRecord record) 
        {
            this.saveState = saveState;
            this.record = record;

            AddToClassList("record");

            var idColumn = new VisualElement();
            idColumn.AddToClassList("idColumn");
            Add(idColumn);

            idLabel = new Label();
            idLabel.AddToClassList("idLabel");
            idColumn.Add(idLabel);

            var dataColumn = new VisualElement();
            dataColumn.AddToClassList("dataColumn");
            Add(dataColumn);

            dataLabel = new Label();
            dataLabel.AddToClassList("dataLabel");
            dataColumn.Add(dataLabel);

            Refresh();
        }

        public void Refresh()
        {
            if (record != null)
            {
                idLabel.text = record.id;
                dataLabel.text = (saveState.GetDataImmediate<dynamic>(record.id).Result as object).ToJson();
            }
            else
            {
                idLabel.text = "<NULL>";
                dataLabel.text = "<NULL>";
            }
        }
    }
}