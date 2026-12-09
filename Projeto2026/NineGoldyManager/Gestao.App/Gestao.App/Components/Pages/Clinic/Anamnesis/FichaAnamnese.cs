namespace Gestao.App.Components.Pages.Clinic.Anamnesis;

public class FichaAnamnese
{
    public string? Paciente { get; set; }
    public DateTime Data { get; set; } = DateTime.Today;

    public List<MedidaRegiao> LadoEsquerdo { get; set; } = MedidaRegiao.CriarPadrao();
    public List<MedidaRegiao> LadoDireito  { get; set; } = MedidaRegiao.CriarPadrao();

    public string? Observacoes { get; set; }

    /// <summary>Traços vetoriais do desenho (JSON). Guarde este campo para poder reabrir e editar o desenho depois.</summary>
    public string? DesenhoJson { get; set; }

    /// <summary>Imagem final (corpo + desenho) em PNG. Útil para PDF/impressão.</summary>
    public byte[]? DesenhoPng { get; set; }
}

public class MedidaRegiao
{
    public string Regiao { get; set; } = "";
    public decimal? Med1 { get; set; }
    public decimal? Med2 { get; set; }
    public decimal? Final { get; set; }

    public static List<MedidaRegiao> CriarPadrao() =>
        new[] { "Braço", "Abdômen Sup.", "Abdômen Med.", "Abdômen Inf.",
                "Quadril", "Interno da Coxa", "Coxa", "Joelho" }
        .Select(r => new MedidaRegiao { Regiao = r }).ToList();
}
