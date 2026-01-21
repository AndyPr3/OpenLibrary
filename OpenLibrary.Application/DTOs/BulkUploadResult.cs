using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenLibrary.Application.DTOs
{
    public class BulkUploadResult
    {
        public int Total { get; set; }
        public int Success { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
