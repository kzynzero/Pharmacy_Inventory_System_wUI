using System.Collections.Generic;
using InventorySystem.Exceptions;
using InventorySystem.Models;

namespace InventorySystem.Generics
{
    //Generic class that can manage any record with an ID
    //where T : IEntity is the bounded type (T must be an IEntity)
    public class DataManager<T> where T : IEntity
    {
        //Dictionary<K,V> works like a HashMap: ID is the key, record is the value
        private Dictionary<string, T> items = new Dictionary<string, T>();

        public int Count
        {
            get { return items.Count; }
        }

        //Add a new record
        public void Add(T item)
        {
            if (item == null)
            {
                throw new InvalidInputException("Record cannot be empty.");
            }

            if (items.ContainsKey(item.Id))
            {
                throw new DuplicateItemException(item.Id);
            }

            items.Add(item.Id, item);
        }

        //Get one record by ID
        public T GetById(string id)
        {
            if (!Exists(id))
            {
                throw new RecordNotFoundException(id);
            }

            return items[id];
        }

        public bool Exists(string id)
        {
            if (id == null)
            {
                return false;
            }

            return items.ContainsKey(id);
        }

        //Get all records
        public List<T> GetAll()
        {
            List<T> list = new List<T>();

            foreach (T item in items.Values)
            {
                list.Add(item);
            }

            return list;
        }

        //Replace a record that has the same ID
        public void Update(T item)
        {
            if (!Exists(item.Id))
            {
                throw new RecordNotFoundException(item.Id);
            }

            items[item.Id] = item;
        }

        public void Delete(string id)
        {
            if (!Exists(id))
            {
                throw new RecordNotFoundException(id);
            }

            items.Remove(id);
        }
    }
}
