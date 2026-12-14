using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_10
{
    public class GenericCache<TKey, TValue>
    {
        private List<TKey> keys = new List<TKey>();
        private List<TValue> values = new List<TValue>();
        private List<DateTime> expiration = new List<DateTime>();

        public void Add(TKey key, TValue value, int seconds)
        {
            keys.Add(key);
            values.Add(value);
            expiration.Add(DateTime.Now.AddSeconds(seconds));
        }

        public TValue Get(TKey key)
        {
            for (int i = 0; i < keys.Count; i++)
            {
                if (keys[i].Equals(key))
                {
                    if (DateTime.Now > expiration[i])
                    {
                        Remove(key);
                        return default(TValue);
                    }

                    return values[i];
                }
            }

            return default(TValue);
        }

        public void Remove(TKey key)
        {
            for (int i = 0; i < keys.Count; i++)
            {
                if (keys[i].Equals(key))
                {
                    keys.RemoveAt(i);
                    values.RemoveAt(i);
                    expiration.RemoveAt(i);
                    return;
                }
            }
        }

        public bool Contains(TKey key)
        {
            for (int i = 0; i < keys.Count; i++)
            {
                if (keys[i].Equals(key))
                {
                    if (DateTime.Now > expiration[i])
                        return false;

                    return true;
                }
            }

            return false;
        }
    }
}
