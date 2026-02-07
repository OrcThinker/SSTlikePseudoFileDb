using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SSTlikePseudoFileDb
{
    public class PseudoSSTDb
    {
        const int segmentRecordAmount = 1000;
        (int, string)[] arr = new(int,string)[1000];
        int currentDbEmptyIndex = 0;
        int currentSegmentIndex = 0;

        public void EmptyMem()
        {
            this.arr = new(int,string)[1000];
            currentDbEmptyIndex = 0;
        }

        public void AppendToMem(int key, string val)
        {
            arr[currentDbEmptyIndex] = (key,val);
            currentDbEmptyIndex++;
            if(currentDbEmptyIndex == arr.Length - 1)
            {
                //Here flush and create a segment
                WriteToDisk();
            }
        }

        public void WriteToDisk()
        {
            //Here I'd have to have read the existing state to know which file index I should use
            string dataAsString = JsonConvert.SerializeObject(this.arr);
            File.WriteAllText($"./segment-{currentSegmentIndex}", dataAsString);
            currentSegmentIndex++;
            EmptyMem();
        }

        public (int,string)? FindInDb(int key)
        {
            //Read current ram
            var found = FindInMemorySegment(key);
            if (found != null)
            {
                return found.Value;
            }

            //Read all the other segments 1 by 1
            for(int i = 0; i < currentSegmentIndex; i++)
            {
                int fileIndex = currentSegmentIndex - i - 1;
                try
                {
                    var fileData = File.ReadAllText($"./segment-{fileIndex}");
                    var itemsInFile = JsonConvert.DeserializeObject<(int, string)[]>(fileData);
                    if(itemsInFile.Any(item => item.Item1 == key))
                    {
                        return itemsInFile.First(item => item.Item1 == key);
                    }
                }
                catch (Exception e) {
                    Console.WriteLine("caught exception on looking in files", e);
                }

            }
            return null;
        }

        public (int, string)? FindInMemorySegment(int key)
        {
            var found = arr.FirstOrDefault(item => item.Item1 == key);
            if(found.Item2 == null)
            {
                return null;
            }
            return found;
        }
    }
}
