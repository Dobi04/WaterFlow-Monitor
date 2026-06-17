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
    public class MoveCanvasItemAction : IUndoableAction
    {
        private CanvasItem _item;
        private double _oldX;
        private double _oldY;

        public string Desctiption => $"Moving card {_item.WaterMeter.Name}";
        public MoveCanvasItemAction(CanvasItem item, double oldX, double oldY)
        {
            _item = item;
            _oldX = oldX;
            _oldY = oldY;
        }

        public void Undo()
        {
            _item.X = _oldX;
            _item.Y = _oldY;
        }
    }
}
