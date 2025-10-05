using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Clinic.DocService.Api.Models
{
    public class DocumentRequest
    {
        public string DocumentType { get; set; } = string.Empty; // ex: "Atestado", "Receita", "Relatorio"
        public object Payload { get; set; }  
    }
}