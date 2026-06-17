using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkService.Interface
{
    public interface IUndoableAction
    {
        void Undo();
        string Desctiption { get; }
    }
}
