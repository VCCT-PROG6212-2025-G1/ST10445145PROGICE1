using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace ST10445145_Prog_ICE_1
{
    class NameList
    {
        private List<string> names = new List<string>();

        // Indexer
        public string this[int index]
        {
            get
            {
                if (index < 0 || index >= names.Count)
                {
                    throw new IndexOutOfRangeException("Index is out of range.");
                }
                return names[index];
            }
            set
            {
                if (index < 0)
                {
                    throw new IndexOutOfRangeException("Index cannot be negative.");
                }

                if (index < names.Count)
                {
                    // Update existing name
                    names[index] = value;
                }
                else
                {
                    // Fill any gaps with empty strings, then add the new name
                    while (names.Count < index)
                    {
                        names.Add(string.Empty);
                    }
                    names.Add(value);
                }
            }
        }

        // Optional: Number of names currently in the list
        public int Count => names.Count;

        // Optional: For debugging
        public override string ToString()
        {
            return string.Join(", ", names);
        }
    }
}
