using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWork1.Shared.Dtos.SherDto
{
    public class ResultSherDto
    {
        public int Id { get; set; }

        public string Nomi { get; set; } = string.Empty;

        public List<string> Jumlalari { get; set; } = new();

        public string AudioPath { get; set; } = string.Empty;

        public int AudioVaqti { get; set; }
    }
}
