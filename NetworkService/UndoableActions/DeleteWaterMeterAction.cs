using NetworkService.Interface;
using NetworkService.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkService.UndoableActions
{
    public class DeleteWaterMeterAction : IUndoableAction
    {
        private ObservableCollection<WaterMeter> _collection;
        private WaterMeter _meter;
        private int _index;

        public string Desctiption => $"Deleting Water meter ID={_meter.Id}";

        public DeleteWaterMeterAction(ObservableCollection<WaterMeter> collection, WaterMeter meter, int index)
        {
            _collection = collection;
            _meter = meter;
            _index = index;
        }

        public void Undo()
        {
            _collection.Insert(_index, _meter);
        }
    }
}
