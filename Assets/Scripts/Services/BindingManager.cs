using System;
using System.Collections.Generic;

public class BindingManager
{
    public class Observable<T>
    {
        private T _value;
        public event Action<T> OnValueChanged;

        public T Value
        {
            get => _value;
            set
            {
                if (!EqualityComparer<T>.Default.Equals(_value, value))
                {
                    _value = value;
                    OnValueChanged?.Invoke(_value);
                }
            }
        }

        public Observable(T initialValue = default)
        {
            _value = initialValue;
        }
    }

    public class ObservableList<T> : List<T>
    {
        public event Action OnListChanged;
        public event Action OnListCleared;
        public event Action<T> OnItemAdded;
        public event Action<T> OnItemRemoved;

        public new void Add(T item)
        {
            base.Add(item);
            OnListChanged?.Invoke();
            OnItemAdded?.Invoke(item);
        }

        public new void Remove(T item)
        {
            base.Remove(item);
            OnListChanged?.Invoke();
            OnItemRemoved?.Invoke(item);
        }

        public new void Clear()
        {
            base.Clear();
            OnListChanged?.Invoke();
            OnListCleared?.Invoke();
        }
    }

    public class ObservableDictionary<TKey, TValue> : Dictionary<TKey, TValue>
    {
        public event Action OnDictionaryChanged;
        public event Action OnDictionaryCleared;
        public event Action<TValue> OnValueChanged;
        public event Action<TValue> OnValueRemoved;
        public event Action<TKey> OnItemAdded;
        public event Action<TKey> OnItemRemoved;

        public new void Add(TKey key, TValue value)
        {
            if (ContainsKey(key))
            {
                this[key] = value;
                OnValueChanged?.Invoke(value);
            }
            else
            {
                base.Add(key, value);
                OnItemAdded?.Invoke(key);
            }
            OnDictionaryChanged?.Invoke();
        }

        public new void Remove(TKey key)
        {
            if (ContainsKey(key))
            {
                if (TryGetValue(key, out TValue value))
                    OnValueRemoved?.Invoke(value);
                base.Remove(key);
                OnItemRemoved?.Invoke(key);
                OnDictionaryChanged?.Invoke();
            }
        }

        public new void Clear()
        {
            base.Clear();
            OnDictionaryChanged?.Invoke();
            OnDictionaryCleared?.Invoke();
        }
    }
}
