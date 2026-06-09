using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdocaoAnimais.Application.Common
{
    public class ApiResponse<T>
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public T? Dados { get; set; }
        public IEnumerable<string>? Erros { get; set; }

        public static ApiResponse<T> Ok(T dados, string mensagem = "Operação realizada com sucesso.")                       
            => new() { Sucesso = true, Dados = dados, Mensagem = mensagem };

        public static ApiResponse<T> Falha(string mensagem, IEnumerable<string>? erros = null)
            => new() { Sucesso = false, Mensagem = mensagem, Erros = erros };
    }
}