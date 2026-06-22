using NetworkService.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkService.ViewModel
{
    public class UndoService
    {
        //Global instance that is viseble true all Application functionalitys
        private static UndoService _instance;
        public static UndoService Instance => _instance ?? (_instance = new UndoService());

        private IUndoableAction _lastAction = null;

        public bool CanUndo => _lastAction != null;
        
        //Saving last action
        public void Register(IUndoableAction action)
        {
            _lastAction = action;
        }

        //Exicuting Undo of the last action
        public void Undo()
        {
            if (_lastAction != null)
            {
                _lastAction.Undo();
                _lastAction = null;
            }
        }

        public void Clear()
        {
            _lastAction = null;
        }
    }
}
