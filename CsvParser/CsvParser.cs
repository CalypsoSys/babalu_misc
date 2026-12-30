using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvExample
{
    public class CsvParser
    {
        private const int ReadBufferSize = 102400;
        private StreamReader _input;

        public CsvParser(StreamReader input)
        {
            _input = input;
        }

        private List<object> SplitLine(char[] buffer, int readSize, ref int pos, out bool eol, out bool eob)
        {
            List<object> output = new List<object>();
            StringBuilder temp = new StringBuilder();
            eol = false;
            eob = false;
            bool inQuote = false;
            for (; pos < readSize && eol == false; pos++)
            {
                char c = buffer[pos];
                if ((c == ',' || c == '\r' || c == '\n') && inQuote == false)
                {
                    output.Add(temp.ToString());
                    temp.Clear();
                    if (c == '\r' && pos < readSize - 1 && buffer[pos + 1] == '\n')
                    {
                        ++pos;
                        eol = true;
                    }
                    else if (c == '\n')
                    {
                        eol = true;
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        if (inQuote)
                        {
                            if ((pos + 1) < readSize && buffer[pos + 1] == '"')
                            {
                                temp.Append(c);
                                ++pos;
                            }
                            else
                            {
                                inQuote = false;
                            }
                        }
                        else
                        {
                            inQuote = true;
                        }
                    }
                    else
                    {
                        temp.Append(c);
                    }
                }
            }

            if (!eol)
                eob = true;

            return output;
        }

        public IEnumerable<List<object>> ReadParseLine()
        {
            int rowStart = 0;
            char[] buffer = new char[ReadBufferSize];
            bool readMore = true;
            int lastPos = ReadBufferSize;
            while (readMore)
            {
                int offset = ReadBufferSize - lastPos;
                Array.Copy(buffer, lastPos, buffer, 0, offset);
                int read = _input.ReadBlock(buffer, offset, lastPos);

                int bufSize;
                if (read == 0 || read < lastPos)
                {
                    readMore = false;
                    bufSize = offset + read;
                }
                else
                {
                    bufSize = ReadBufferSize;
                }

                int pos = 0;
                rowStart = 0;
                while (pos < bufSize)
                {
                    rowStart = pos;
                    List<object> row = SplitLine(buffer, bufSize, ref pos, out bool eol, out _);
                    if (eol)
                    {
                        yield return row;
                        rowStart = pos;
                    }
                    else if (!readMore)
                    {
                        // Treat EOF as a newline when the final record has no terminator.
                        char[] final = new char[bufSize - rowStart + 1];
                        Array.Copy(buffer, rowStart, final, 0, final.Length - 1);
                        final[final.Length - 1] = '\n';
                        int start = 0;
                        row = SplitLine(final, final.Length, ref start, out bool complete, out _);
                        if (!complete) throw new InvalidDataException("Unclosed CSV quote.");
                        yield return row;
                    }
                }
                if (readMore && rowStart == 0)
                    throw new InvalidDataException("A CSV record must fit inside the read buffer.");
                lastPos = rowStart;
            }
        }
    }
}
