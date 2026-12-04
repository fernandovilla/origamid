using FluentValidation;
using Gestao.Domain.Interfaces;
using Gestao.Domain.Model.Anamnesis;
using Gestao.Domain.Model.Customers;

namespace Gestao.Domain.Model.Anamnesis
{
    public class Anamnesis0010001Model : IStatusManager
    {
        public Guid Id { get; set; }
        public Guid? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        
        #region Hábitos Diários

        public bool PraticaEsporte { get; set; } = false;
        public string? QuaisEsporte { get; set; }
        public string? FrequenciaEsporte { get; set; }

        public bool UsaLentesContato { get; set; } = false;
        public string? QuaisLentesContato { get; set; }

        public bool Tabagismo { get; set; } = false;
        public string? CigarrosDiaTabagismo { get; set; } 
        public bool BebidaAlcoolica { get; set; } = false;
        public string? FrequenciaBebidaAlcoolica { get; set; }

        public bool Drogas { get; set; } = false;
        public string? QuaisDrogas { get; set; }

        public QualidadeSonoEnum QualidadeSono { get; set; } = QualidadeSonoEnum.Boa;
        public string? HorasNoiteSono { get; set; }

        public bool ExposicaoSol { get; set; } = false;
        public bool UsaFiltroSolar { get; set; } = false;

        public string? CoposAguaDia { get; set; } 
        public QualidadeAlimentacaoEnum QualidadeAlimentacao { get; set; } = QualidadeAlimentacaoEnum.Saudavel;
        public string? AlimentosPreferencia { get; set; }
        public string? Dieta { get; set; }
        public FuncionamentoIntestinoEnum FuncionamentoIntestino { get; set; } = FuncionamentoIntestinoEnum.Tres_Quarto_VezesSemana;

        public DateTimeOffset? DataUltimaMenstruacao { get; set; } = DateTimeOffset.UtcNow;
        public bool CicloMenstrualRegular { get; set; } = true;
        
        public bool Gestante { get; set; } = false;
        public bool Gestacoes { get; set; } = false;
        public int? QuantidadeGestacoes { get; set; }

        public bool MetodoContraceptivo { get; set; } = false;
        public string? QuaisMetodoContraceptivo { get; set; }

        public bool CuidadosDiarios { get; set; } = false;
        public string? QuaisCuidadosDiarios { get; set; }

        public bool UtilizouAcidosPele { get; set; } = false;
        public string? QuaisAcidosPele { get; set; }

        #endregion

        #region Histórico Clínico

        public bool TratamentoMedico { get; set; } = false;
        public string? QuaisTratamentoMedico { get; set; }
        public bool Alergias { get; set; } = false;
        public string? QuaisAlergias { get; set; }
        public bool Diabetico { get; set; } = false;
        public bool Medicamentos { get; set; } 
        public string? QuaisMedicamentos { get; set; } 
        public bool Proteses { get; set; } = false;
        public string? QuaisProteses { get; set; } 
        public bool Cirurgia { get; set; } = false;
        public string? QuaisCirurgia { get; set; }
        public bool HistoricoFamiliarOncologico { get; set; } = false;
        public string? QuaisHistoricoFamiliarOncologico { get; set; }
        public bool HistoricoFamiliarDoencas { get; set; } = false;
        public string? QuaisHistoricoFamiliarDoencas { get; set; }
        public bool DisturbiosHormonais { get; set; } = false;
        public string? QuaisDisturbiosHormonais { get; set; }
        public bool DisturbiosMetabolicos { get; set; } = false;
        public string? QuaisDisturbiosMetabolicos { get; set; }
        public bool PossuiTendenciaQueloides { get; set; } = false;  
        public bool EplepsiasConvulsao { get; set; } = false;
        public string? QuaisEplepsiasConvulsao { get; set; }
        public bool AlteracoesPsicologicas { get; set; }
        public string? QuaisAlteracoesPsicologicas {get;set;}
        public bool PossuiHerniaAbdominal {get;set;}
        public bool HipoHipertensaoArterial {get;set;}
        public bool DisturbioCirculatorio {get;set;}
        public bool AlteracoesCardiacas {get;set;}
        public bool DisturbioRenal {get;set;}
        public bool DisturbioRespiratorio {get;set;}
        public bool DisturbioGastroIntestinal {get;set;}
        public bool Estresse {get;set;}
        public bool ReacaoAlergicaAnestesico {get;set;}
        public string? QuaisAnestesicos {get;set;}

        #endregion

        #region Histórico Estético e Cirúrgico

        public bool FezTratamentoEstetico {get;set;}
        public string? QuaisTratamentoEstetico {get;set;}
        public bool FezTratamentoDermato {get;set;}
        public string? QuaisTratamentoDermato {get;set;}
        public bool CirurgiaPlasticaEstetica  {get;set;}
        public string? QuaisCirurgiaEstetica {get;set;}
        public bool CirurgiaReparadora {get;set;}
        public string? QuaisCirurgiaReparadora {get;set;}
        public bool ImplanteDentario {get;set;}
        

        #endregion


        public StatusEnum Status { get; set; } = StatusEnum.Normal;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
        public DateTimeOffset? UpdatedAt { get; set; }   
        public DateTimeOffset? DeletedAt { get; set; }   
    }

    public enum QualidadeSonoEnum
    {
        Boa = 0,
        Regular = 1,
        Ruim = 2
    }

    public enum QualidadeAlimentacaoEnum
    {
        Saudavel = 0,
        Ruim = 1,
    }

    public enum FuncionamentoIntestinoEnum
    {
        Uma_Duas_VezesSemana = 0,
        Uma_Duas_VezesDia = 1,
        Tres_Quarto_VezesSemana = 2,
        Mais_Trez_VezesDia = 3
    }
}