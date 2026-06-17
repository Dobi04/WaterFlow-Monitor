using NetworkService.Interface;
using NetworkService.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkService.ViewModel
{
    public class AddWatermeterAction : IUndoableAction
    {
        private ObservableCollection<WaterMeter> _collection;
        private WaterMeter _meter;

        public string Desctiption => $"Adding Water meter ID={_meter.Id}";

        public AddWatermeterAction(ObservableCollection<WaterMeter> collection, WaterMeter meter)
        {
            _collection = collection;
            _meter = meter;
        }

        public void Undo()
        {
            _collection.Remove(_meter);
        }
    }
}
