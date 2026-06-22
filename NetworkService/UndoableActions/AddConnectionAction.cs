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
    public class AddConnectionAction : IUndoableAction
    {
        private readonly ObservableCollection<Connection> _collection;
        private readonly Connection _connection;

        public string Desctiption => $"Adding connection from {_connection.From.CenterX} to {_connection.From.CenterY}";

        public AddConnectionAction(ObservableCollection<Connection> collection, Connection connection)
        {
            _collection = collection;
            _connection = connection;
        }

        public void Undo()
        {
            _collection.Remove(_connection);
        }
    }
}
