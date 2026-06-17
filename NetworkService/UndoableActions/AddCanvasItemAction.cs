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
    public class AddCanvasItemAction : IUndoableAction
    {
        private ObservableCollection<CanvasItem> _collection;
        private CanvasItem _item;

        public string Desctiption => $"Adding card {_item.WaterMeter.Name} on canvas";

        public AddCanvasItemAction(ObservableCollection<CanvasItem> collection, CanvasItem item)
        {
            _collection = collection;
            _item = item;
        }


        public void Undo()
        {
            _collection.Remove(_item);
        }
    } 
}
