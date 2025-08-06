using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using System.Collections.Generic;

class Atividade
{
    public string? code { get; set; }
    [JsonProperty("text")]
    public string? texto { get; set; }
}

class Simples
{
    public string? optante { get; set; }
    public string? data_opcao { get; set; }
    public string? data_exclusao { get; set; }
    public string? ultima_atualizacao { get; set; }
}

class Empresa
{
    public string? abertura { get; set; }
    public string? situacao { get; set; }
    public string? tipo { get; set; }
    public string? nome { get; set; }
    public string? porte { get; set; }
    public string? natureza_juridica { get; set; }
    public List<Atividade>? atividade_principal { get; set; }
    public List<Atividade>? atividades_secundarias { get; set; }
    public string? logradouro { get; set; }
    public string? numero { get; set; }
    public string? municipio { get; set; }
    public string? bairro { get; set; }
    public string? uf { get; set; }
    public string? cep { get; set; }
    public string? data_situacao { get; set; }
    public string? cnpj { get; set; }
    public string? ultima_atualizacao { get; set; }
    public string? status { get; set; }
    public string? fantasia { get; set; }
    public string? complemento { get; set; }
    public string? email { get; set; }
    public string? telefone { get; set; }
    public string? efr { get; set; }
    public string? motivo_situacao { get; set; }
    public string? situacao_especial { get; set; }
    public string? data_situacao_especial { get; set; }
    public string? capital_social { get; set; }
    public Simples? simples { get; set; }
    public Simples? simei { get; set; }
}

class Program
{
    static void Main()
    {
        string pastaJson = "ReceitaWS";
        string caminhoCsv = "ReceitaWS_Consolidado.csv";

        var sb = new StringBuilder();

        // Cabeçalho
        sb.AppendLine("CNPJ,Nome,Tipo,Situacao,Porte,Natureza Juridica,Abertura,Logradouro,Numero,Bairro,Municipio,UF,CEP,Simples Optante,Simei Optante,Telefone,Capital Social,Status,Atividade Principal,Atividades Secundarias");

        // Carregar todos os arquivos JSON da pasta
        var arquivosJson = Directory.GetFiles(pastaJson, "*.json");
        var empresas = new List<Empresa>();

        foreach (var arquivo in arquivosJson)
        {
            string json = File.ReadAllText(arquivo);
            var empresa = JsonConvert.DeserializeObject<Empresa>(json);
            if (empresa != null)
            {
                empresas.Add(empresa);
            }
        }

        // Gerar linhas do CSV
        foreach (var empresa in empresas)
        {
            string atividadePrincipal = string.Join(" | ",
                empresa.atividade_principal != null
                    ? empresa.atividade_principal.Select(a => a.texto ?? "")
                    : new List<string>()
            );

            string atividadesSecundarias = string.Join(" | ",
                empresa.atividades_secundarias != null
                    ? empresa.atividades_secundarias.Select(a => a.texto ?? "")
                    : new List<string>()
            );

            sb.AppendLine($"{empresa.cnpj ?? ""},{empresa.nome ?? ""},{empresa.tipo ?? ""},{empresa.situacao ?? ""},{empresa.porte ?? ""},{empresa.natureza_juridica ?? ""},{empresa.abertura ?? ""},{empresa.logradouro ?? ""},{empresa.numero ?? ""},{empresa.bairro ?? ""},{empresa.municipio ?? ""},{empresa.uf ?? ""},{empresa.cep ?? ""},{empresa.simples?.optante ?? ""},{empresa.simei?.optante ?? ""},{empresa.telefone ?? ""},{empresa.capital_social ?? ""},{empresa.status ?? ""},\"{atividadePrincipal}\",\"{atividadesSecundarias}\"");
        }

        File.WriteAllText(caminhoCsv, sb.ToString(), Encoding.UTF8);
        Console.WriteLine("✅ CSV gerado com sucesso!");
    }
}
