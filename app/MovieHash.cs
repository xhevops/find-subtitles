using System;
using System.IO;

namespace FindSubtitles
{
    static class MovieHash
    {
        const int ChunkSize = 65536;

        public static string Of(string path)
        {
            using (var file = File.OpenRead(path))
            {
                if (file.Length < ChunkSize * 2) return null;
                var sum = (ulong)file.Length;
                sum = AddChunk(file, 0, sum);
                sum = AddChunk(file, file.Length - ChunkSize, sum);
                return sum.ToString("x16");
            }
        }

        static ulong AddChunk(Stream file, long start, ulong sum)
        {
            var chunk = new byte[ChunkSize];
            file.Position = start;
            var read = 0;
            while (read < ChunkSize)
            {
                var count = file.Read(chunk, read, ChunkSize - read);
                if (count == 0) break;
                read += count;
            }
            unchecked
            {
                for (var offset = 0; offset < ChunkSize; offset += 8) sum += BitConverter.ToUInt64(chunk, offset);
            }
            return sum;
        }
    }
}
