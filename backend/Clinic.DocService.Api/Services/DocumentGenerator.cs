using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Clinic.DocService.Api.Models;

namespace Clinic.DocService.Api.Services
{ 
 
    public class DocumentGenerator
    {
        public string Generate(DocumentRequest request)
        {
            // 1️⃣ Converte o payload em JSON
            string json = JsonSerializer.Serialize(request.Payload, new JsonSerializerOptions { WriteIndented = true });

            // 2️⃣ Lógica de validação genérica
            if (string.IsNullOrWhiteSpace(request.DocumentType))
                throw new ArgumentException("O tipo de documento é obrigatório.");

            // 3️⃣ Simula geração de documento (no futuro aqui vai gerar PDF, DOCX, etc.)
            string simulatedResult = $"Documento gerado com sucesso!\n" +
                                     $"Tipo: {request.DocumentType}\n" +
                                     $"Conteúdo JSON:\n{json}";

            return simulatedResult;
        }
    }
}
